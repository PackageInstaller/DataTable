using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FlopGameHeroItemUIController : UIControllerBase
{
	private CharacterListItemUIController m_itemCtrl;

	public CharacterShowInfo m_chr;

	public int m_index;

	[AutoBind("./AttachRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./MaskImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_maskImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./CannotEngaged", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_cannotEngaged;

	[AutoBind("./Engaged", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_engaged;

	[AutoBind("./Selected", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selected;

	public int IndexCtrl => m_index;

	public event Action<FlopGameHeroItemUIController> EventOnHeroItemClick;

	public void ShowView(CharacterShowInfo p1, int p2)
	{
		m_chr = p1;
		m_index = p2;
		m_itemCtrl.Initialize(p1, p2, CharacterListItemUIController.CharacterListItemType.CharacterChg);
		m_panelState.SetToUIStateExtra("Normal");
		bool p3 = GameStaticVar.gamePlayer._0024rDD().DeadCharIds.Contains(m_chr.m_info._0024IJC());
		m_cannotEngaged.SetActiveSafely(p3);
	}

	public void SetSelect(bool p1)
	{
		m_itemCtrl.SetSelect(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath));
		gameObject.transform.SetParent(m_dummy.transform, worldPositionStays: false);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		m_itemCtrl.EventOnHeroItemClick = OnClick;
	}

	private void OnClick(CharacterListItemUIController p1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(this);
		}
	}
}
