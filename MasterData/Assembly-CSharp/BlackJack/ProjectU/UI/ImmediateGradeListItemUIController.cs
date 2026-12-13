using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ImmediateGradeListItemUIController : UIControllerBase
{
	public StaticActor m_actor;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroBg;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public bool IsSelect { get; private set; }

	public event Action<ImmediateGradeListItemUIController> EventOnBoxClicked;

	public void ShowItem(StaticActor _1)
	{
		m_actor = _1;
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
		IsSelect = _1;
		m_selectImage.SetActiveSafely(IsSelect);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnBoxClicked != null)
		{
			EventOnBoxClicked(this);
		}
	}

	private void ShowInternal()
	{
		UIUtility.SetSmallHeadIcon(m_heroImage, m_heroBg, m_actor._0024MIC());
	}
}
