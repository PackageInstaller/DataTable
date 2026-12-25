using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SelectCardChrPreview : UIControllerBase
{
	private int mChrID;

	public Action<int> onPreviewChr;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./NameButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previewBtn;

	[AutoBind("./NameButton/InfoGroup/SurnameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text NameText1;

	[AutoBind("./NameButton/InfoGroup/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text NameText2;

	[AutoBind("./NameButton/InfoGroup/NameText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text NameText3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap.Init(m_staticHeroWrap);
		m_previewBtn.onClick.RemoveAllListeners();
		m_previewBtn.onClick.AddListener(OnPreviewChr);
	}

	public void ShowChar(int p1)
	{
		mChrID = p1;
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		m_heroWrap.SetActor(p1, EFlatActorRootType.SelectCard, EFlatActorResourceType.Character, EFlatActorType.Spine);
		string text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
		for (int i = 0; i < text.Length && i < 3; i++)
		{
			switch (i)
			{
			case 0:
				NameText1.text = $"{text.get_Chars(i)}";
				break;
			case 1:
				NameText2.text = $"{text.get_Chars(i)}";
				break;
			case 2:
				NameText3.text = $"{text.get_Chars(i)}";
				break;
			}
		}
	}

	public void OnPreviewChr()
	{
		if (onPreviewChr != null)
		{
			onPreviewChr(mChrID);
		}
	}
}
