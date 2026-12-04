using UnityEngine;

namespace IQIGame.Onigao.GameAOT;

public static class HUDUtil
{
	public static Color EvaluateColorOverlay(HUDNumberSetting attrib, float currentDuration, float duration)
	{
		if (!attrib.ColorOverlayEnabled || attrib.ColorOverlay == null)
		{
			return Color.white;
		}
		float time = ((duration > 0f) ? Mathf.Clamp01(currentDuration / duration) : 0f);
		Color result = attrib.ColorOverlay.Evaluate(time);
		result.a = 1f;
		return result;
	}

	public static bool CalculateAnimation(HUDNumberSetting attrib, float currentDuration, float fBaseScale, float fScreenScaleX, float fScreenScaleY, float fDurationTime, Vector2 moveOffset, out float fAlpha, out float fScale, out Vector2 move)
	{
		fAlpha = attrib.AlphaCurve.Evaluate(currentDuration);
		fScale = attrib.ScaleCurve.Evaluate(currentDuration) * fBaseScale;
		float num = attrib.MoveXCurve.Evaluate(currentDuration);
		float num2 = attrib.MoveYCurve.Evaluate(currentDuration);
		if (attrib.ScreenAlign)
		{
			move = new Vector2(0f, num2 * fScreenScaleY);
		}
		else
		{
			move = new Vector2(((float)attrib.OffsetX + num * moveOffset.x) * fScreenScaleX, ((float)attrib.OffsetY + num2 * moveOffset.y) * fScreenScaleY);
		}
		return currentDuration > fDurationTime;
	}

	public static void PlayAnimation(HUDNumberEntry pNode, bool bFirst, HUDNumberSetting attrib, bool bPause, float fBaseScale, float rRenderCurrentDuration, float fScreenScaleX, float fScreenScaleY, float fDurationTime)
	{
		float currentDuration = Time.time - pNode.m_fStartTime;
		if (bPause)
		{
			currentDuration = rRenderCurrentDuration;
		}
		bool bStop = CalculateAnimation(attrib, currentDuration, fBaseScale, fScreenScaleX, fScreenScaleY, fDurationTime, pNode.m_vMoveDis, out var fAlpha, out var fScale, out var move);
		float fAlpha2 = pNode.m_fAlpha;
		Color color = EvaluateColorOverlay(attrib, currentDuration, fDurationTime);
		bool flag = pNode.m_colorOverlay != color;
		pNode.m_colorOverlay = color;
		float fAniScale = pNode.m_fAniScale;
		float x = pNode.m_vMove.x;
		float y = pNode.m_vMove.y;
		pNode.m_fAlpha = fAlpha;
		pNode.m_fAniScale = fScale;
		pNode.m_vMove = move;
		pNode.m_bStop = bStop;
		if (bPause)
		{
			pNode.m_bStop = false;
		}
		int num = (int)(fAlpha * 255f + 0.5f);
		if (num < 0)
		{
			num = 0;
		}
		if (num > 255)
		{
			num = 255;
		}
		byte a = (byte)num;
		bool flag2 = bFirst || (pNode.UpdateScreenPos(attrib) | flag);
		if (!flag2)
		{
			if (Mathf.Abs(fAlpha2 - pNode.m_fAlpha) > 0.0001f)
			{
				flag2 = true;
			}
			if (!flag2 && Mathf.Abs(fAniScale - pNode.m_fAniScale) > 0.0001f)
			{
				flag2 = true;
			}
			if (!flag2 && Mathf.Abs(x - pNode.m_vMove.x) > 0.0001f)
			{
				flag2 = true;
			}
			if (!flag2 && Mathf.Abs(y - pNode.m_vMove.y) > 0.0001f)
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			fScale *= pNode.m_fScale;
			Vector2 vMove = pNode.m_vMove;
			for (int num2 = pNode.m_aSprite.size - 1; num2 >= 0; num2--)
			{
				HUDVertex hUDVertex = pNode.m_aSprite[num2];
				hUDVertex.Move = vMove;
				hUDVertex.WorldPos = pNode.m_vPos;
				hUDVertex.Scale = fScale;
				Color32 clrRD = hUDVertex.baseColor * color;
				clrRD.a = a;
				hUDVertex.clrLU = (hUDVertex.clrLD = (hUDVertex.clrRU = (hUDVertex.clrRD = clrRD)));
				hUDVertex.hudMesh.VertexDirty();
			}
		}
	}
}
