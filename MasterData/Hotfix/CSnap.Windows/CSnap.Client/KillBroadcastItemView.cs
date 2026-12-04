using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class KillBroadcastItemView : UIListTemplateBase
{
	[SerializeField]
	public string animKillTips;

	[SerializeField]
	public UILayoutGroup uiLayoutGroup;

	[SerializeField]
	public Animation anim;

	[SerializeField]
	public UITextMeshPro txt_target;

	[SerializeField]
	public UITextMeshPro txt_caster;

	[SerializeField]
	public Image img_KillIcon;

	[SerializeField]
	public Image img_ObjectIcon;

	[SerializeField]
	public Image img_KilledIcon;

	[SerializeField]
	public GameObject img_streakkill_bg;

	[SerializeField]
	public UITextMeshPro txt_streakkill;

	public UIComponentBase[] RefreshComponentList;

	public void PlayAnim(string animName)
	{
		if (anim != null)
		{
			anim.Play(animName);
		}
	}

	public bool IsAnimPlaying()
	{
		if (anim != null)
		{
			return anim.isPlaying;
		}
		return false;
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
}
