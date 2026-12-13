using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankUIBossTipController : UIControllerBase
{
	private GDTribulationBattleRecordInfo m_recordInfo;

	private GameObjectPool<GDTribulationRankUICharTipController> m_charPool = new GameObjectPool<GDTribulationRankUICharTipController>();

	private SoulAbyssReinforceInfoCtrl m_reinforceInfoCtrl;

	[AutoBind("./HeroGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImage;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./ItemGroup/CharImage1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_prefab;

	[AutoBind("./YuanxiTip", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_reinforceGo;

	[AutoBind("./MagnifierButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_reinforceBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_charPool.Setup(m_prefab, m_content);
		m_reinforceBtn.onClick.AddListener(OnReinforceClick);
	}

	public void UpdatePanel(int _1, int _1, GDTribulationBattleRecordInfo _1)
	{
		ConfigDataGDTribulationBossBattleInfo configDataGDTribulationBossBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationBossBattleInfo(_1);
		if (configDataGDTribulationBossBattleInfo == null || _1 == null)
		{
			return;
		}
		m_bossImage.sprite = AssetUtility.GetSprite(configDataGDTribulationBossBattleInfo.BossIconResPath);
		int num = 0;
		foreach (CharSimpleInfo charInfo in _1.CharInfos)
		{
			m_charPool.Refresh(num++, out var _).UpdatePanel(charInfo, _1.SPCharIds.ContainsKey(charInfo.CharId));
		}
		m_charPool.DeactiveFrom(num);
		m_recordInfo = _1;
		m_reinforceInfoCtrl?.Hide();
		m_reinforceBtn.SetActiveSafely(!m_recordInfo.ReInforceSkills.IsNullOrEmpty());
	}

	private void OnReinforceClick()
	{
		if (m_reinforceInfoCtrl == null)
		{
			m_reinforceInfoCtrl = m_reinforceGo.AddPrefabController<SoulAbyssReinforceInfoCtrl>();
			m_reinforceInfoCtrl.Show(m_recordInfo.ReInforceSkills);
		}
		else
		{
			m_reinforceInfoCtrl.Show(m_recordInfo.ReInforceSkills);
		}
	}
}
