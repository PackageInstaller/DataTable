using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroInfoAttrDetail : UIBaseNode
{
	protected class UIB_UIN_HeroInfoAttrDetail
	{
		public ExButton buttonClose { get; protected set; }

		public GameObject attMould { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonClose", out var value);
			buttonClose = value;
			__binding.TryGetVariableValue<GameObject>("attMould", out var value2);
			attMould = value2;
		}
	}

	private ListScrollAdapter<UIN_CommonAttribute> attrs;

	private HeroData _heroData;

	protected UIB_UIN_HeroInfoAttrDetail ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroInfoAttrDetail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		attrs = InitListScroll<UIN_CommonAttribute>(ui.attMould, OnAttrChanged);
		ui.buttonClose.onClick.AddListener(OnClickHide);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_heroData = null;
	}

	protected override void OnDispose()
	{
	}

	public void Show(HeroData heroData)
	{
		_heroData = heroData;
		if (heroData != null)
		{
			Show();
			int[] detailAttributeIds = APIUIHeroInfo.DetailAttributeIds;
			attrs.RefillCells(detailAttributeIds.Length);
		}
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		int num = APIUIHeroInfo.DetailAttributeIds[index];
		int attr = _heroData.GetAttr(num);
		item.Show(num, attr);
	}

	private void OnClickHide()
	{
		Hide();
	}
}
