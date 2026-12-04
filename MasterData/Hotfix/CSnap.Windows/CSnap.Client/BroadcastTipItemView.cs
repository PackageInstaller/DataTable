using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class BroadcastTipItemView : AUIItemView
{
	[SerializeField]
	public Animation anim;

	[SerializeField]
	public GameObject rootGObj;

	[SerializeField]
	public Image icon;

	[SerializeField]
	public UITextMeshPro text;

	[SerializeField]
	private string broadcast_fadeIn;

	public void SetShow(bool bValue)
	{
		gameObject.SetActive(bValue);
	}

	public virtual void OnEnter(BroadCastTraceData data)
	{
		if (anim != null)
		{
			if (string.IsNullOrEmpty(broadcast_fadeIn))
			{
				string animation = "Ani_" + gameObject.name + "_In";
				if (anim.GetClip(animation) != null)
				{
					anim.get_Item(animation).time = 0f;
					anim.Sample();
					anim.Play(animation);
				}
			}
			else
			{
				anim.get_Item(broadcast_fadeIn).time = 0f;
				anim.Play(broadcast_fadeIn);
			}
		}
		if (text != null)
		{
			ulong strId = (ulong)data.tbTipConfig.Content.Value;
			if (data.userData == null || data.userData.Length == 0)
			{
				text.SetText(strId);
			}
			else
			{
				text.SetText(strId, data.userData);
			}
		}
		if (icon != null && data.tbTipConfig.Icon != 0)
		{
			UIUtils.SetImageAsync(data.tbTipConfig.Icon, icon);
		}
	}

	public virtual void OnEnter(ModeBroadcastPanelController.TraceData traceData)
	{
		if (anim != null && !string.IsNullOrEmpty(broadcast_fadeIn))
		{
			anim.get_Item(broadcast_fadeIn).time = 0f;
			anim.Play(broadcast_fadeIn);
		}
		if (traceData.itemView.text != null)
		{
			ulong strId = (ulong)traceData.tbTipConfig.Content.Value;
			if (traceData.userData == null || traceData.userData.Length == 0)
			{
				traceData.itemView.text.SetText(strId);
			}
			else
			{
				traceData.itemView.text.SetText(strId, traceData.userData);
			}
		}
		if (traceData.itemView.icon != null && traceData.tbTipConfig.Icon != 0)
		{
			UIUtils.SetImageAsync(traceData.tbTipConfig.Icon, traceData.itemView.icon);
		}
		if (!string.IsNullOrEmpty(traceData.tbTipConfig.Fadeinsfx))
		{
			AudioManager.Instance.PostVFXEvent(traceData.tbTipConfig.Fadeinsfx);
		}
		traceData.PlayAnim("Ani_" + traceData.itemView.gameObject.name + "_In");
	}

	public virtual void OnDuration(float deltaTime, ModeBroadcastPanelController.TraceData traceData)
	{
	}

	public virtual void OnExit(ModeBroadcastPanelController.TraceData traceData)
	{
	}
}
