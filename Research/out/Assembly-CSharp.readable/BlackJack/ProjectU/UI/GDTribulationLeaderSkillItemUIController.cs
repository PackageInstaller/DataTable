using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationLeaderSkillItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leaderObj;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./LockText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_lockText;

	[AutoBind("./ScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, true)]
	public UnderscoreLinkText m_descText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (null != m_descText)
		{
			m_descText.SetContentAutoData(new LinkClickAutoShowData(p1: false));
		}
	}

	public void UpdateItem(int p1)
	{
		ConfigDataGDTribulationLeaderSkillInfo configDataGDTribulationLeaderSkillInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderSkillInfo(p1);
		if (configDataGDTribulationLeaderSkillInfo == null)
		{
			m_stateCtrl.SetToUIStateExtra("None");
			return;
		}
		bool flag = GameStaticVar.gamePlayer._0024HVD(p1);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra(flag ? "Normal" : "Lock");
		}
		m_nameText.SetTextSafely(configDataGDTribulationLeaderSkillInfo.SkillName);
		m_descText.SetTextSafely(configDataGDTribulationLeaderSkillInfo.SkillDesc);
		m_lockText.SetTextSafely(configDataGDTribulationLeaderSkillInfo.UnlockDesc);
		if (m_iconImage != null)
		{
			m_iconImage.sprite = (string.IsNullOrEmpty(configDataGDTribulationLeaderSkillInfo.SkillIcon) ? null : AssetUtility.GetSprite(configDataGDTribulationLeaderSkillInfo.SkillIcon));
		}
		m_leaderObj.SetActiveSafely(p2: true);
	}
}
