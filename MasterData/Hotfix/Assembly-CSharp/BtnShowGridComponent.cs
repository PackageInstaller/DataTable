using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class BtnShowGridComponent : MonoBehaviour
{
	public Transform Grid;

	public Transform buttonAddTo;

	public Transform textAddTo;

	public GameObject buttonOrigin;

	public GameObject textOrigin;

	public string folderPath;

	private string[] _options;

	private Action<int> _onSelect;

	private string _character = "hhhh";

	private bool _initOver;

	private List<GameObject> buttonList = new List<GameObject>();

	private List<GameObject> textList = new List<GameObject>();

	public void Btn_showGrid()
	{
		Grid.gameObject.SetActive(value: true);
	}

	public void Btn_closeGrid()
	{
		Grid.gameObject.SetActive(value: false);
	}

	public void Btn_select(GameObject sender)
	{
		int obj = int.Parse(sender.name);
		_onSelect(obj);
		Btn_closeGrid();
	}

	private void Update()
	{
		textAddTo.localPosition = buttonAddTo.localPosition;
	}

	public void showContent(string characterName, string[] options, Action<int> callback_onSelect)
	{
		if (_character == characterName && _initOver)
		{
			return;
		}
		_character = characterName;
		_initOver = true;
		_options = options;
		_onSelect = callback_onSelect;
		Sprite sprite = Resources.Load<Sprite>("UI/texture/PortraitIcon/艾琳01_team");
		if (sprite == null)
		{
			return;
		}
		string text = ((folderPath != null) ? (folderPath + characterName + "/") : ("Recordings/" + characterName + "/"));
		for (int i = 0; i < options.Length; i++)
		{
			Texture2D texture2D = new Texture2D(200, 200);
			if (File.Exists(text + options[i] + ".png"))
			{
				texture2D.LoadImage(File.ReadAllBytes(text + options[i] + ".png"));
			}
			else
			{
				texture2D = sprite.texture;
			}
			Sprite sprite2 = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
			createButtonAndTxt(sprite2, options[i], i);
		}
		for (int j = options.Length; j < buttonList.Count; j++)
		{
			buttonList.get_Item(j).SetActive(value: false);
			textList.get_Item(j).SetActive(value: false);
		}
	}

	private void createButtonAndTxt(Sprite sprite, string text, int ind)
	{
		if (buttonList.Count > ind)
		{
			buttonList.get_Item(ind).GetComponent<Image>().sprite = sprite;
			textList.get_Item(ind).GetComponent<Text>().text = text;
		}
		else
		{
			GameObject button = UnityEngine.Object.Instantiate(buttonOrigin, buttonAddTo);
			button.name = ind.ToString();
			button.GetComponent<Button>().onClick.AddListener(() =>
			{
				Btn_select(button);
			});
			button.GetComponent<Image>().sprite = sprite;
			buttonList.Add(button);
			GameObject gameObject = UnityEngine.Object.Instantiate(textOrigin, textAddTo);
			gameObject.GetComponent<Text>().text = text;
			textList.Add(gameObject);
		}
		buttonList.get_Item(ind).SetActive(value: true);
		textList.get_Item(ind).SetActive(value: true);
	}
}
