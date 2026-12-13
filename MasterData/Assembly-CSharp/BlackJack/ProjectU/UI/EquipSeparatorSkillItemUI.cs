using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorSkillItemUI : UIControllerBase
{
	public CharacterSkillItemUIController m_skillItemUIController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUiState;

	[AutoBind("./SkillIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillIconDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = Object.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath), m_skillIconDummy.transform);
		m_skillItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(gameObject);
	}

	public void RefreshUI(int _1, SkillTypeEnum _1, bool _1, IStaticActor _1)
	{
		m_skillItemUIController.ShowSkillItemInfo(_1, _1, SkillStatus.Learned, _1: true, _1: false, UISkillStatus.Unknow, _1);
		if (_1)
		{
			m_mainUiState.SetToUIStateExtra("Lock", true);
		}
		else if (_1 == 0)
		{
			m_mainUiState.SetToUIStateExtra("Empty", true);
		}
	}
}
