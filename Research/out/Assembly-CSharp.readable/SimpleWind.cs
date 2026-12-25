using System;
using BlackJack;
using UnityEngine;

[ExecuteInEditMode]
internal class SimpleWind : MonoBehaviour
{
	[Header("Directional")]
	public Vector3 mWindDirectional = Vector3.down;

	public AnimationCurve mWindDirectionalIntensity;

	public float mWindDirectionalInterval = 1f;

	public float mWindDirectionalSpeed = 1f;

	[Range(0.0001f, 0.5f)]
	public float mWindDirectionalKeep = 0.1f;

	[Header("Point")]
	public Vector3 mWindPoint = Vector3.zero;

	public AnimationCurve mWindPointIntensity;

	public float mWindPointIntensityScale = 1f;

	public float mWindPointInterval = 1f;

	public float mWindPointSpeed = 1f;

	[Range(0.0001f, 0.5f)]
	public float mWindPointKeep = 0.1f;

	[Header("GustDirectional")]
	public Vector3 mGustWindDirectional = Vector3.down;

	public float mGustWindDirectionalIntensity;

	public float mGustWindDirectionalSpeed = 1f;

	public float mGustWindDirectionalStartDistance;

	public float mGustWindDirectionalInterval = 1f;

	[Range(0.0001f, 0.5f)]
	public float mGustWindDirectionalKeep = 0.1f;

	[Header("GustPoint")]
	public Vector3 mGustWindPointPosition = Vector3.zero;

	public float mGustWindPointIntensity;

	public float mGustWindPointSpeed = 1f;

	public float mGustWindPointInterval = 1f;

	[Range(0.0001f, 0.5f)]
	public float mGustWindPointKeep = 0.1f;

	[Header("UnifiedSelfWind")]
	public float mUnifiedSelfWindIntensity;

	public float mUnifiedSelfWindWaveConstantTime;

	public float mUnifiedSelfWindWaveSineTime = 1f;

	private CWindShaderConstants mWindManager = new CWindShaderConstants();

	private CWindManager mWindManager2;

	private CWindShaderConstants.CDirectionalWind mDirectionalWind;

	private CWindShaderConstants.CPointWind mPointWind;

	private float mGustDirectionalWindTime;

	private float mGustPointWindTime;

	private void Update()
	{
		mWindManager2 = ((mWindManager2 == null) ? new CWindManager(mWindManager) : mWindManager2);
		mDirectionalWind = ((mDirectionalWind == null) ? mWindManager.GetDirectionalWind() : mDirectionalWind);
		mPointWind = ((mPointWind == null) ? mWindManager.GetPointWind() : mPointWind);
		float num = 0f;
		if (mWindDirectionalIntensity != null)
		{
			num = mWindDirectionalIntensity.Evaluate(Time.time) * Vector3.Distance(mWindDirectional, Vector3.zero);
		}
		if (mDirectionalWind != null)
		{
			mDirectionalWind.m_direction = mWindDirectional;
			mDirectionalWind.m_intensity = num / 180f * (float)Math.PI;
			mDirectionalWind.m_speed = mWindDirectionalSpeed;
			mDirectionalWind.m_interval = mWindDirectionalInterval;
			mDirectionalWind.m_keep = mWindDirectionalKeep;
		}
		float num2 = 0f;
		if (mWindPointIntensity != null)
		{
			num2 = mWindPointIntensity.Evaluate(Time.time);
		}
		if (mPointWind != null)
		{
			mPointWind.m_position = mWindPoint;
			mPointWind.m_intensity = num2 / 180f * (float)Math.PI * mWindPointIntensityScale;
			mPointWind.m_interval = mWindPointInterval;
			mPointWind.m_speed = mWindPointSpeed;
			mPointWind.m_keep = mWindPointKeep;
		}
		if (mGustDirectionalWindTime >= mGustWindDirectionalInterval)
		{
			mGustDirectionalWindTime -= mGustWindDirectionalInterval;
			if (mWindManager2.CreateWind(CWindManager.CWind.EType.GustDirectional, mGustWindDirectionalInterval).m_shaderConstant is CWindShaderConstants.CGustDirectionalWind cGustDirectionalWind)
			{
				cGustDirectionalWind.m_direction = mGustWindDirectional.normalized;
				cGustDirectionalWind.m_intensity = mGustWindDirectionalIntensity / 180f * (float)Math.PI;
				cGustDirectionalWind.m_speed = mGustWindDirectionalSpeed;
				cGustDirectionalWind.m_startDistance = mGustWindDirectionalStartDistance;
				cGustDirectionalWind.m_keep = mGustWindDirectionalKeep;
			}
		}
		mGustDirectionalWindTime += Time.deltaTime;
		if (mGustPointWindTime != mGustWindPointInterval)
		{
			mGustPointWindTime -= mGustWindPointInterval;
			if (mWindManager2.CreateWind(CWindManager.CWind.EType.GustPoint, mGustWindPointInterval).m_shaderConstant is CWindShaderConstants.CGustPointWind cGustPointWind)
			{
				cGustPointWind.m_position = mGustWindPointPosition;
				cGustPointWind.m_intensity = mGustWindPointIntensity / 180f * (float)Math.PI;
				cGustPointWind.m_speed = mGustWindPointSpeed;
				cGustPointWind.m_keep = mGustWindPointKeep;
			}
		}
		mWindManager2.Update();
	}
}
