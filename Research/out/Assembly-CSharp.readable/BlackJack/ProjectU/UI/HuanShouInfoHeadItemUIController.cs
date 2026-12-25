using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouInfoHeadItemUIController : UIControllerBase
{
	public ConfigDataSBSectHuanShouBaseInfo m_huanShouConf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	[AutoBind("./MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterImage;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	public bool IsUnLock { get; private set; }

	public event Action<HuanShouInfoHeadItemUIController> EventOnClick;

	public void ShowItem(ConfigDataSBSectHuanShouBaseInfo p1, bool p2)
	{
		m_huanShouConf = p1;
		IsUnLock = p2;
		ShowInternal();
	}

	public void SetSelect(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}

	private void ShowInternal()
	{
		SetSelect(p1: false);
		m_monsterImage.sprite = AssetUtility.GetSprite(m_huanShouConf.HeadImage);
		m_text.text = "";
		m_ctrl.SetToUIStateExtra(IsUnLock ? "Available" : "Lock");
		int charId = m_huanShouConf.CharId;
		string characterCircleHeadIconPath = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId).GetCharacterCircleHeadIconPath();
		m_monsterImage.sprite = AssetUtility.GetSprite(characterCircleHeadIconPath);
	}
}
