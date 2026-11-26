using Azur.Gameplay.World.BRG;
using AzurEngine.Streaming.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using Unity.Mathematics;
using UnityEngine;

public class ComponentShake : MonoBehaviour
{
	[Header("Shake")]
	public float speed = 30f;

	public float amount = 0.2f;

	public float duration = 0.2f;

	public bool triggerShake;

	public bool triggerShakePosChange;

	public bool triggerShakeBlink;

	public bool triggerShakeBlinkJustFire;

	private bool isFlag;

	private Vector3 originalPosition;

	public float shakeTimer = 0.2f;

	[Header("Blink")]
	public bool useBlink = true;

	public Color blinkColor = Color.white;

	[Range(0f, 1f)]
	public float blinkRange = 1f;

	private Transform m_OriginalTrans;

	private Transform m_Trans;

	private BreakItemRenderer m_BreakItemRenderer;

	private float4 rimLightColor;

	private bool HasBrgData => m_BreakItemRenderer != null;

	public void SetPosition(BreakItemRenderer breakItemRenderer = null)
	{
		if (!isFlag)
		{
			m_Trans = transform;
			m_OriginalTrans = transform;
			isFlag = true;
			originalPosition = transform.position;
		}
		ChangeBreakItemRenderer(breakItemRenderer);
	}

	public void ChangeBreakItemRenderer(BreakItemRenderer breakItemRenderer)
	{
		m_BreakItemRenderer = breakItemRenderer;
	}

	public void SetPosShake(bool isReset, float intensity)
	{
		if (!(m_Trans == null) && !(m_OriginalTrans == null))
		{
			if (isReset)
			{
				m_Trans.position = originalPosition;
			}
			else
			{
				Vector3 position = m_Trans.position;
				position.x = originalPosition.x + Mathf.Sin(Time.time * speed) * amount;
				m_Trans.position = position;
			}
			float fresnelPow = (1f - blinkRange) * 2f;
			rimLightColor = new float4(blinkColor.r, blinkColor.g, blinkColor.b, blinkColor.a);
			if (HasBrgData)
			{
				int curAoiObjID = m_BreakItemRenderer.GetCurAoiObjID();
				Matrix4x4 trs = Matrix4x4.TRS(m_Trans.position, m_OriginalTrans.rotation, m_OriginalTrans.lossyScale);
				Singleton<BrgManager>.Get().UpdateAoiPos(curAoiObjID, trs, rimLightColor, intensity, fresnelPow);
			}
		}
	}

	public void JustSetShakeBlink(float intensity)
	{
		float fresnelPow = (1f - blinkRange) * 2f;
		rimLightColor = new float4(blinkColor.r, blinkColor.g, blinkColor.b, blinkColor.a);
		if (HasBrgData)
		{
			int curAoiObjID = m_BreakItemRenderer.GetCurAoiObjID();
			Matrix4x4 trs = Matrix4x4.TRS(m_Trans.position, m_OriginalTrans.rotation, m_OriginalTrans.lossyScale);
			Singleton<BrgManager>.Get().UpdateAoiPos(curAoiObjID, trs, rimLightColor, intensity, fresnelPow);
		}
	}

	public void StopTick()
	{
		triggerShake = false;
		triggerShakeBlink = false;
		triggerShakePosChange = false;
		triggerShakeBlinkJustFire = false;
		shakeTimer = duration;
		SetPosShake(isReset: true, 0f);
	}

	public void Tick()
	{
		if (!triggerShake || shakeTimer <= 0f || m_Trans == null)
		{
			return;
		}
		if (triggerShakeBlink && triggerShakePosChange)
		{
			SetPosShake(isReset: false, 1f);
		}
		else if (triggerShakeBlink && !triggerShakeBlinkJustFire)
		{
			triggerShakeBlinkJustFire = true;
			JustSetShakeBlink(1f);
		}
		shakeTimer -= Time.deltaTime;
		if (shakeTimer <= 0f)
		{
			if (triggerShakeBlink && triggerShakePosChange)
			{
				SetPosShake(isReset: true, 0f);
			}
			else if (triggerShakeBlink)
			{
				JustSetShakeBlink(0f);
			}
			triggerShake = false;
			triggerShakePosChange = false;
			triggerShakeBlink = false;
			triggerShakeBlinkJustFire = false;
			shakeTimer = duration;
		}
	}

	private void OnDisable()
	{
		isFlag = false;
	}

	private void OnDestroy()
	{
		isFlag = false;
	}
}
