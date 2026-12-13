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

	public void ShowGainPanel(int _1, bool _1)
	{
		string text = "";
		string text2 = "";
		bool flag = true;
		if (_1)
		{
			ConfigDataUnrealSeaAnniversaryVoiceInfo configDataUnrealSeaAnniversaryVoiceInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryVoiceInfo(_1);
			flag = configDataUnrealSeaAnniversaryVoiceInfo != null;
			ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ((configDataUnrealSeaAnniversaryVoiceInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(configDataUnrealSeaAnniversaryVoiceInfo.PerformanceId));
			text2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/Bailangzhuchao_ABS/Bailangzhuchao_07.png@Bailangzhuchao_07";
			text = ((configDataCharacterPerformanceInfo != null) ? configDataCharacterPerformanceInfo.Name : "");
			text = string.Format(StringTableId.StringTableId_BLZCGain1.GetString(), text);
		}
		else
		{
			ConfigDataUnrealSeaAnniversaryNewsInfo configDataUnrealSeaAnniversaryNewsInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryNewsInfo(_1);
			flag = configDataUnrealSeaAnniversaryNewsInfo != null;
			if (configDataUnrealSeaAnniversaryNewsInfo != null)
			{
				text = string.Format(StringTableId.StringTableId_BLZCGain2.GetString(), configDataUnrealSeaAnniversaryNewsInfo.Name);
				text2 = configDataUnrealSeaAnniversaryNewsInfo.ICON;
			}
		}
		if (flag)
		{
			m_tip.SetTextSafely(text);
			m_icon.SetSpriteSafely(text2);
			m_mainStateController.SetToUIStateExtra("Show");
		}
	}

	private void OnCloseBtnClick()
	{
		m_mainStateController.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				gameObject.SetActiveSafely(_1: false);
			}
		});
	}
}
