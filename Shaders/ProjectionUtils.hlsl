#ifndef PROJECTION_UTILS_INCLUDED
#define PROJECTION_UTILS_INCLUDED

// Returns the linear eye depth for orthographic projection.
float LinearEyeDepthOrthographic(float rawDepth)
{
#if UNITY_REVERSED_Z
    return lerp(_ProjectionParams.z, _ProjectionParams.y, rawDepth);
#else
    return lerp(_ProjectionParams.y, _ProjectionParams.z, rawDepth);
#endif
}

// Returns the linear eye depth considering the camera projection type.
float LinearEyeDepthConsiderProjection(float rawDepth)
{
    float perspectiveDepth = LinearEyeDepth(rawDepth, _ZBufferParams);
    float orthographicDepth = LinearEyeDepthOrthographic(rawDepth);

    return lerp(perspectiveDepth, orthographicDepth, unity_OrthoParams.w);
}

// One over the view depth as a linear function of device coordinates, for a mirror whose near plane is
// tilted onto the glass, for each eye. All zero for every other camera.
float4 _VFMirrorDepth[2];

bool IsMirrorDepth()
{
    return any(_VFMirrorDepth[0] != 0.0);
}

// View depth of a raw device depth in a mirror, at most the far plane (which the sky lies behind).
float MirrorViewDepth(float2 uv, float deviceDepth, uint eye)
{
    // Weighted instead of indexed: with an index or a condition the D3D11 compiler fails on the stereo variants.
    float4 toDepth = lerp(_VFMirrorDepth[0], _VFMirrorDepth[1], (float)eye);
    float rcpDepth = dot(toDepth, ComputeClipSpacePosition(uv, deviceDepth));
    return rcp(max(rcpDepth, rcp(_ProjectionParams.z)));
}

// View depth of the glass. The fog up to there belongs to the camera looking at the mirror.
float MirrorGlassDepth(float2 uv, uint eye)
{
    return MirrorViewDepth(uv, UNITY_NEAR_CLIP_VALUE, eye);
}

float RawDepthFromLinearEyeDepth(float eyeDepth)
{
    return (rcp(max(eyeDepth, 1e-8)) - _ZBufferParams.w) / _ZBufferParams.z;
}

#endif