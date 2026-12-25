using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCGainPanelUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Group/Root/Information/icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Group/Root/Information/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tip;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
	}

	public void ShowGainPanel(int p1, bool p2)
	{
		string p3 = "";
		string p4 = "";
		bool flag = true;
		if (p2)
		{
			ConfigDataUnrealSeaAnniversaryVoiceInfo configDataUnrealSeaAnniversaryVoiceInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryVoiceInfo(p1);
			flag = configDataUnrealSeaAnniversaryVoiceInfo != null;
			ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ((configDataUnrealSeaAnniversaryVoiceInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(configDataUnrealSeaAnniversaryVoiceInfo.PerformanceId));
			p4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/Bailangzhuchao_ABS/Bailangzhuchao_07.png@Bailangzhuchao_07";
			p3 = ((configDataCharacterPerformanceInfo != null) ? configDataCharacterPerformanceInfo.Name : "");
			p3 = string.Format(StringTableId.StringTableId_BLZCGain1.GetString(), p3);
		}
		else
		{
			ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(p1);
			flag = configDataUnrealSeaAnniversaryNewsInfo != null;
			if (configDataUnrealSeaAnniversaryNewsInfo != null)
			{
				p3 = string.Format(StringTableId.StringTableId_BLZCGain2.GetString(), configDataUnrealSeaAnniversaryNewsInfo.Name);
				p4 = configDataUnrealSeaAnniversaryNewsInfo.ICON;
			}
		}
		if (flag)
		{
			m_tip.SetTextSafely(p3);
			m_icon.SetSpriteSafely(p4);
			m_mainStateController.SetToUIStateExtra("Show");
		}
	}

	private void OnCloseBtnClick()
	{
		m_mainStateController.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (p1)
			{
				gameObject.SetActiveSafely(p2: false);
			}
		});
	}
}
