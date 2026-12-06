using System.Collections;
using System.Collections.Generic;
using Html2UnityRich;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NoticeInfoItemCtrl : HotBehaviour
{
	public Text Title;

	public TextMeshProUGUI Info;

	public Text Foot;

	public Image AdvertImage;

	public Button ImgBtn;

	private string _url;

	private string _advertUrl;

	public static NoticeInfoItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Notice/NoticeInfoItem", -1, string.Empty).GetHotComponent<NoticeInfoItemCtrl>();
	}

	public void Init(Dictionary<string, object> item)
	{
		HtmlNode htmlNode = Html2UnityRichMgr.CreateHtmlRootNode(item.get_Item("content").ToString()).ToPropNode().ToUnityRichNode();
		string text = htmlNode.ToTextProRichText();
		if (string.IsNullOrEmpty(text))
		{
			Info.text = item.get_Item("content").ToString();
		}
		else
		{
			Info.text = text;
		}
		RichTextClick.Init(Info).DisposeRichText();
		Title.text = item.get_Item("title").ToString();
		Foot.text = item.get_Item("footer").ToString();
		FontAreaChanges(Info);
		ImgBtn.onClick.RemoveAllListeners();
		if (item.ContainsKey("img_url"))
		{
			List<object> list = item.get_Item("img_url") as List<object>;
			if (list.Count > 0 && !string.IsNullOrEmpty(list.get_Item(0).ToString()))
			{
				_advertUrl = list.get_Item(0).ToString();
				StartCoroutine(DownloadImage());
			}
			if (list.Count > 1 && !string.IsNullOrEmpty(list.get_Item(1).ToString()))
			{
				_url = list.get_Item(1).ToString();
				ImgBtn.onClick.AddListener(OnClickAdvertImg);
			}
			Title.transform.parent.gameObject.SetActive(list.Count == 0);
		}
		else
		{
			AdvertImage.gameObject.SetActive(value: false);
		}
	}

	private void FontAreaChanges(TextMeshProUGUI text)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, component.rect.size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, text.preferredHeight);
	}

	private void FatherAreaChanges(Text text)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (!(text.preferredHeight > 300f)) ? (300f + size.y * 0.5f) : text.preferredHeight);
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
			AdvertImage.SetNativeSize();
			AdvertImage.gameObject.SetActive(value: true);
		}
	}

	private void OnClickAdvertImg()
	{
		Application.OpenURL(_url);
	}
}
