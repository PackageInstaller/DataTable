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
		GameObject p = Object.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath), m_skillIconDummy.transform);
		m_skillItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(p);
	}

	public void RefreshUI(int p1, SkillTypeEnum p2, bool p3, IStaticActor p4)
	{
		m_skillItemUIController.ShowSkillItemInfo(p1, p2, SkillStatus.Learned, p4: true, p5: false, UISkillStatus.Unknow, p4);
		if (p3)
		{
			m_mainUiState.SetToUIStateExtra("Lock", p2: true);
		}
		else if (p1 == 0)
		{
			m_mainUiState.SetToUIStateExtra("Empty", p2: true);
		}
	}
}
