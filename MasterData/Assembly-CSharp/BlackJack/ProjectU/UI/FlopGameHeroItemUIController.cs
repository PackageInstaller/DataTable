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

	public void ShowView(CharacterShowInfo _1, int _1)
	{
		m_chr = _1;
		m_index = _1;
		m_itemCtrl.Initialize(_1, _1, CharacterListItemUIController.CharacterListItemType.CharacterChg);
		m_panelState.SetToUIStateExtra("Normal");
		bool flag = GameStaticVar.gamePlayer._0024fyd().DeadCharIds.Contains(m_chr.m_info._0024QeC());
		m_cannotEngaged.SetActiveSafely(flag);
	}

	public void SetSelect(bool _1)
	{
		m_itemCtrl.SetSelect(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath));
		gameObject.transform.SetParent(m_dummy.transform, worldPositionStays: false);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterListItemUIController>(gameObject);
		m_itemCtrl.EventOnHeroItemClick = OnClick;
	}

	private void OnClick(CharacterListItemUIController _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(this);
		}
	}
}
