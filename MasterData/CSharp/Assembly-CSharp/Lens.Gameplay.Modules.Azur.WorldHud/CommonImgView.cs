using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class CommonImgView : HudViewHandler
{
	private string m_AnimIn;

	private string m_AnimOut;

	private Animator m_Animator;

	private LImage m_ImageComponent;

	private bool m_LastVisible;

	private CommonImgData Data => m_DataHandler as CommonImgData;

	public override void OnReset()
	{
		base.OnReset();
		m_Animator = null;
		m_AnimIn = string.Empty;
		m_AnimOut = string.Empty;
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		m_Animator = gameObject.GetComponentInChildren<Animator>();
		m_ImageComponent = gameObject.GetComponent<LImage>();
		m_ImageComponent?.LoadSprite(Data.ImageSourcePath);
		m_ImageComponent?.SetNativeSize();
		gameObject.transform.localScale = Data.Scale;
	}

	protected override void SetActive(bool active)
	{
		if (m_Animator != null)
		{
			m_Animator.SetBool("show", active);
		}
		else
		{
			m_gameObject?.SetActive(active);
		}
	}

	public override void CaculateTransform()
	{
		if (m_DataHandler.HudType == WorldHudDefine.EWorldHudType.CommonImage)
		{
			base.CaculateTransform();
		}
	}
}
