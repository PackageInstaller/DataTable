using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class WeaponSkinKillFeedbackItemView : AUIItemView
{
	[SerializeField]
	public CanvasGroup canvasGroup;

	[SerializeField]
	public Animation anim;

	[SerializeField]
	public Animation iconAnim;

	[SerializeField]
	public List<WeaponSkinKillFeedbackStateItemView> StateList;

	public string[] KillAmountArry;

	public string[] IconKillAmountArry;

	public string[] AudioArry;

	public UIComponentBase[] RefreshComponentList;

	public string KillOut;

	public string IconKillOut;

	public UITextMeshPro KillCount;

	public UITextMeshPro KillCount2;

	public UITextMeshPro KillText;

	public bool WaitingFadeOut;

	public void PlayFadeOut()
	{
		StopCurAnimAndPlay(anim, KillOut);
		StopCurAnimAndPlay(iconAnim, IconKillOut);
	}

	public void StopCurAnimAndPlay(uint index)
	{
		if (index < KillAmountArry.Length)
		{
			StopCurAnimAndPlay(anim, KillAmountArry[index]);
		}
		if (index < IconKillAmountArry.Length)
		{
			StopCurAnimAndPlay(iconAnim, IconKillAmountArry[index]);
		}
	}

	public void RefreshUIComp()
	{
		if (RefreshComponentList != null)
		{
			UIComponentBase[] refreshComponentList = RefreshComponentList;
			for (int i = 0; i < refreshComponentList.Length; i++)
			{
				refreshComponentList[i]?.Refresh();
			}
		}
	}

	public void PlayKillAudio(uint killCount)
	{
		if (AudioArry == null || AudioArry.Length == 0)
		{
			if (killCount >= 5)
			{
				AudioManager.Instance.PostVFXEvent("Play_ui_shoot_killcontinue_5");
			}
			else
			{
				AudioManager.Instance.PostVFXEvent($"Play_ui_shoot_killcontinue_{killCount + 1}");
			}
		}
		else if (killCount >= AudioArry.Length)
		{
			AudioManager.Instance.PostVFXEvent(AudioArry[AudioArry.Length - 1]);
		}
		else
		{
			AudioManager.Instance.PostVFXEvent(AudioArry[killCount]);
		}
	}

	public void StopCurAnimAndPlay(Animation targetAnim, string animName)
	{
		if (targetAnim.isPlaying)
		{
			targetAnim.Stop();
		}
		if (targetAnim != null && targetAnim.get_Item(animName) != null)
		{
			targetAnim.get_Item(animName).time = 0f;
			targetAnim.Play(animName);
		}
	}

	public void PlayCountStateAnim(uint killCount)
	{
		WaitingFadeOut = true;
		string text = killCount.ToString();
		KillCount.text = text;
		if (KillCount2 != null)
		{
			KillCount2.text = text;
		}
		if (killCount > 1)
		{
			KillText.SetText(110038uL);
		}
		else
		{
			KillText.SetText(11535uL);
		}
	}
}
