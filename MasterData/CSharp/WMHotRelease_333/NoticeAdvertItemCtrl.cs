using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoticeAdvertItemCtrl : HotBehaviour
{
	public Image AdvertImage;

	public Text EventName;

	private string _url;

	private string _advertUrl;

	public static NoticeAdvertItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Notice/NoticeAdvertItem", -1, string.Empty).GetHotComponent<NoticeAdvertItemCtrl>();
	}

	public void ShowImage(int index)
	{
	}

	public void Init(Dictionary<string, object> item, CallbackVoid callback)
	{
		gameObject.GetComponent<Toggle>().onValueChanged.AddListener(OnClickUse);
		List<object> list = item.get_Item("img_url") as List<object>;
		EventName.text = item.get_Item("short_title").ToString();
		_advertUrl = list.get_Item(0).ToString();
		_url = list.get_Item(1).ToString();
		StartCoroutine(DownloadImage());
	}

	private IEnumerator DownloadImage()
	{
		WWW www = new WWW(_advertUrl);
		yield return www;
		if (www != null && string.IsNullOrEmpty(www.error))
		{
			Texture2D texture = www.texture;
			Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
			AdvertImage.sprite = sprite;
			AdvertImage.gameObject.SetActive(value: true);
		}
	}

	private void OnClickUse(bool isOn)
	{
		if (isOn)
		{
			Application.OpenURL(_url);
		}
	}
}
