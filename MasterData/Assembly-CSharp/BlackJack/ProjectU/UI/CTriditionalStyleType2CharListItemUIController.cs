using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2CharListItemUIController : UIControllerBase
{
	private List<CTriditionalStyleType2CharListItemBuffUIController> m_bufItemList = new List<CTriditionalStyleType2CharListItemBuffUIController>();

	[AutoBind("./Mask/HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	[AutoBind("./Name", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_charNameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bufRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (GameObject child in gameObject.GetChildren())
		{
			if (child.name.Contains("BuffItem"))
			{
				GameObjectUtility.AddControllerToGameObject<CTriditionalStyleType2CharListItemBuffUIController>(child);
			}
		}
	}

	public void Init()
	{
		m_bufItemList.Clear();
		foreach (GameObject child in gameObject.GetChildren())
		{
			if (child.name.Contains("BuffItem"))
			{
				CTriditionalStyleType2CharListItemBuffUIController cTriditionalStyleType2CharListItemBuffUIController = GameObjectUtility.AddControllerToGameObject<CTriditionalStyleType2CharListItemBuffUIController>(child);
				cTriditionalStyleType2CharListItemBuffUIController.Init();
				m_bufItemList.Add(cTriditionalStyleType2CharListItemBuffUIController);
			}
		}
	}

	public void UpdateItem(int _1)
	{
		ConfigDataCTriditionalStyleExtCharsInfo configDataCTriditionalStyleExtCharsInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExtCharsInfo(_1);
		if (configDataCTriditionalStyleExtCharsInfo == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataCTriditionalStyleExtCharsInfo.CharId);
		if (configDataCharacterInfo != null)
		{
			ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo();
			if (characterShowInfo != null)
			{
				m_charImage.sprite = AssetUtility.GetSprite(characterShowInfo.Head);
			}
			m_charNameText.SetTextSafely(configDataCharacterInfo.Name);
		}
		for (int i = 0; i < m_bufItemList.Count; i++)
		{
			if (i < configDataCTriditionalStyleExtCharsInfo.CharBufGroupList.Count)
			{
				ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(configDataCTriditionalStyleExtCharsInfo.CharBufGroupList.get_Item(i));
				int num = configDataCTriditionalStyleBufGroupInfo?.BufList.GetValueSafely(configDataCTriditionalStyleBufGroupInfo.BufList.Count - 1, 0) ?? 0;
				m_bufItemList.get_Item(i).UpdateBuf(num, configDataCTriditionalStyleExtCharsInfo.BuffDesc);
				m_bufItemList.get_Item(i).SetActiveSafely(_1: true);
			}
			else if (i - configDataCTriditionalStyleExtCharsInfo.CharBufGroupList.Count < configDataCTriditionalStyleExtCharsInfo.CharAssistList.Count)
			{
				m_bufItemList.get_Item(i).UpdateBattleAssist(configDataCTriditionalStyleExtCharsInfo.CharAssistList.get_Item(i - configDataCTriditionalStyleExtCharsInfo.CharBufGroupList.Count).BattleAssistId);
				m_bufItemList.get_Item(i).SetActiveSafely(_1: true);
			}
			else
			{
				m_bufItemList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}
}
