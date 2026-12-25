using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouChallengeRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController[] m_rewardIconCtrls = new CommonItemIconUIController[3];

	[AutoBind("./QualityGroup/DoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_finishState;

	[AutoBind("./QualityGroup/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardRarityState;

	[AutoBind("./HarmGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_targetDamageText;

	[AutoBind("./Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reward1Dummy;

	[AutoBind("./Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reward2Dummy;

	[AutoBind("./Dummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reward3Dummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardIconCtrls[0] = CommonItemIconUIController.CreateItemIcon(m_reward1Dummy.transform, null, p3: true, p4: true);
		m_rewardIconCtrls[1] = CommonItemIconUIController.CreateItemIcon(m_reward2Dummy.transform, null, p3: true, p4: true);
		m_rewardIconCtrls[2] = CommonItemIconUIController.CreateItemIcon(m_reward3Dummy.transform, null, p3: true, p4: true);
	}

	public void FillInfo(DamageRewardInfo p1, bool p2)
	{
		m_finishState.SetActive(p2);
		m_rewardRarityState.SetToUIStateExtra(UIUtility.GetRarityStateName((Rarity)p1.Rarity));
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(p1.Damage);
		m_targetDamageText.SetTextSafely(formatDamageNum);
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.DropId, out var p3);
		for (int i = 0; i < m_rewardIconCtrls.Length; i++)
		{
			if (i >= p3.Count)
			{
				m_rewardIconCtrls[i].gameObject.SetActive(value: false);
				continue;
			}
			m_rewardIconCtrls[i].gameObject.SetActive(value: true);
			m_rewardIconCtrls[i].SetItemInfo(p3.get_Item(i));
			if (p2)
			{
				m_rewardIconCtrls[i].ShowTakenState();
			}
		}
	}
}
