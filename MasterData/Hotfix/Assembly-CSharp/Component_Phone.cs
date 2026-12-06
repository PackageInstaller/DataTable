using System;
using System.Text;
using Framework.Helper;
using Framework.Resource;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.UI;

public class Component_Phone : MonoBehaviour
{
	private static readonly string _PATH_ICON_BG = "Naninovel/Backgrounds/PhoneCharacter/";

	private static readonly int _MAX_CHAR_NUM = 18;

	private static readonly int _MIN_CHAR_NUM = 9;

	[Header("左节点")]
	public GameObject uiObj_leftNode;

	[Header("右节点")]
	public GameObject uiObj_rightNode;

	[Header("选择节点")]
	public GameObject uiObj_middleNode;

	public GameObject uiObj_selectNode;

	public GameObject uiObj_selectNode1;

	public Text uiText_selectTalk;

	public Text uiText_selectTalk1;

	[Header("人名")]
	public Text uiText_characterName;

	[Header("头像")]
	public Image uiImage_icon;

	public Image uiImage_icon1;

	public Image uiImage_icon2;

	[Header("对话内容")]
	public Text uiText_talkContent;

	public Text uiText_talkContentCopy;

	public Text uiText_talkContent1;

	public Text uiText_talkContent1Copy;

	private string[] _multiContents;

	private Action<int> _action;

	public void RefreshData(GameData_PhoneModeContent phoneMode, Action<int> action = null)
	{
		_action = action;
		GLMisc.SetActive(uiObj_leftNode, phoneMode.chatType == 1);
		GLMisc.SetActive(uiObj_middleNode, phoneMode.chatType == 2);
		GLMisc.SetActive(uiObj_rightNode, phoneMode.chatType == 3);
		Sprite sprite = Singleton<AssetsManager>.Get().Load<Sprite>(_PATH_ICON_BG + phoneMode.iconName);
		Image image = uiImage_icon2;
		Image image2 = uiImage_icon1;
		Sprite sprite2 = (uiImage_icon.sprite = sprite);
		Sprite sprite4 = (image2.sprite = sprite2);
		image.sprite = sprite4;
		uiText_characterName.text = phoneMode.buddyName;
		Text text = uiText_talkContent1Copy;
		Text text2 = uiText_talkContent1;
		Text text3 = uiText_talkContentCopy;
		string text4 = (uiText_talkContent.text = AdjustContent(phoneMode.chatContent));
		string text6 = (text3.text = text4);
		string text8 = (text2.text = text6);
		text.text = text8;
		if (phoneMode.chatType == 2)
		{
			_multiContents = phoneMode.chatContent.Split('|');
			if (_multiContents.Length == 1)
			{
				GLMisc.SetActive(uiObj_selectNode, in_enable: true);
				GLMisc.SetActive(uiObj_selectNode1, in_enable: false);
				uiText_selectTalk.text = _multiContents[0];
			}
			else if (_multiContents.Length == 2)
			{
				GLMisc.SetActive(uiObj_selectNode, in_enable: true);
				GLMisc.SetActive(uiObj_selectNode1, in_enable: true);
				uiText_selectTalk.text = _multiContents[0];
				uiText_selectTalk1.text = _multiContents[1];
			}
		}
	}

	private string AdjustContent(string chatContent)
	{
		char[] array = chatContent.ToCharArray();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		if (array.Length < _MIN_CHAR_NUM)
		{
			for (int i = 0; i < _MIN_CHAR_NUM; i++)
			{
				stringBuilder.Append((array.Length <= i) ? "   " : ((object)array[i]));
			}
			return stringBuilder.ToString();
		}
		char[] array2 = array;
		foreach (char value in array2)
		{
			num++;
			stringBuilder.Append(value);
			if (num > _MAX_CHAR_NUM)
			{
				stringBuilder.Append("\n");
				num = 0;
			}
		}
		return stringBuilder.ToString();
	}

	public void CB_SelectFirst()
	{
		CommonSet(0);
	}

	public void CB_SelectSecond()
	{
		CommonSet(1);
	}

	private void CommonSet(int index)
	{
		_action?.Invoke(index + 1);
		GLMisc.SetActive(uiObj_leftNode, in_enable: false);
		GLMisc.SetActive(uiObj_middleNode, in_enable: false);
		GLMisc.SetActive(uiObj_rightNode, in_enable: true);
		Text text = uiText_talkContent1Copy;
		string text2 = (uiText_talkContent1.text = AdjustContent(_multiContents[index]));
		text.text = text2;
	}
}
