using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MailItemCtrl : HotBehaviour
{
	public Toggle ItemToggle;

	public Text ExpirationTimeText;

	public Text TitleText;

	public GameObject AttachmentTips;

	public Text AttachmentText;

	public GameObject NoRes;

	public RawImage ResIcon;

	public GameObject HaveGetMask;

	public GameObject MailRedPoint;

	public GameObject ShowPanel;

	public GameObject HidePanel;

	public GameObject MapInfoGetMask;

	public Image RarityLine;

	private bool _isGet;

	private bool _isRead;

	private bool _isAward;

	private int _sendTime;

	private int _keepTimes;

	private int _deleteTime;

	private string _mailTitle;

	private string _mailID;

	private string _mailTemplateId;

	private string _type;

	private int _resCount;

	private int _remainDays;

	private CallBackDic _callback;

	private string _res;

	private int _index;

	private bool _hasSwitchReadState;

	public static MailItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Mails/MailItem", -1, string.Empty).GetHotComponent<MailItemCtrl>();
	}

	private void Awake()
	{
		RedPoint.Show(MailRedPoint.transform);
		MailRedPoint.SetActive(value: false);
	}

	public void Init(GameObject ToggleGroup, Dictionary<string, object> mailData, int index, CallBackDic callback)
	{
		_callback = callback;
		_index = index;
		_isGet = bool.Parse(mailData.get_Item("isGet").ToString());
		_isRead = bool.Parse(mailData.get_Item("isRead").ToString());
		_isAward = bool.Parse(mailData.get_Item("isAward").ToString());
		_sendTime = int.Parse(mailData.get_Item("sendTime").ToString());
		_mailTitle = mailData.get_Item("mailTitle").ToString();
		_mailID = mailData.get_Item("mailId").ToString();
		_mailTemplateId = mailData.get_Item("mailTemplateId").ToString();
		_type = mailData.get_Item("type").ToString();
		_res = mailData.get_Item("awards").ToString();
		_keepTimes = int.Parse(mailData.get_Item("keepTimes").ToString());
		_deleteTime = int.Parse(mailData.get_Item("deleteTime").ToString());
		_remainDays = WMUtilTime.DaysRemaining(_deleteTime);
		TitleText.text = _mailTitle;
		ExpirationTimeText.text = string.Format(HotBehaviour.LANG("653"), _remainDays);
		ItemToggle.group = ToggleGroup.GetComponent<ToggleGroup>();
		ItemToggle.onValueChanged.AddListener(OnClickChose);
		RarityLine.gameObject.SetActive(!string.IsNullOrEmpty(_res));
		if (!string.IsNullOrEmpty(_res))
		{
			string[] array = _res.Split(';');
			_resCount = array.Length;
			string[] array2 = array[0].Split('-');
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(int.Parse(array2[1]));
			WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
			{
				ResIcon.SetNativeSize();
			});
			LogicUtils.RefreshRarityLineColor(RarityLine, readOnlyDictionary.get_Item("rarity"));
		}
		AttachmentTips.SetActive(!string.IsNullOrEmpty(_res));
		RefreshUIStateWhenHasRead(_isRead);
		if (_isGet)
		{
			HaveGetMask.SetActive(value: true);
			ShowMapInfoHaveGotMask();
		}
		OnClickChose(isOn: false);
	}

	public void OnClickChose(bool isOn)
	{
		if (isOn)
		{
			TitleText.text = $"<color=#373632>{_mailTitle}</color>";
			ExpirationTimeText.text = string.Format("<color=#504e4a>{0}</color>", string.Format(HotBehaviour.LANG("653"), _remainDays));
			AttachmentText.text = string.Format("<color=#504e4a>{0}</color>", HotBehaviour.LANG("429").Replace("#", _resCount.ToString()));
			ShowPanel.SetActive(value: true);
			HidePanel.SetActive(value: false);
			CallBack();
		}
		else
		{
			TitleText.text = $"<color=#e8e4dd>{_mailTitle}</color>";
			ExpirationTimeText.text = string.Format("<color=#908f8a>{0}</color>", string.Format(HotBehaviour.LANG("653"), _remainDays));
			AttachmentText.text = string.Format("<color=#908f8a>{0}</color>", HotBehaviour.LANG("429").Replace("#", _resCount.ToString()));
			ShowPanel.SetActive(value: false);
			HidePanel.SetActive(value: true);
		}
	}

	private void CallBack()
	{
		if (_callback != null)
		{
			RefreshUIStateWhenHasRead(hasRead: true);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("sendTime", (object)_sendTime);
			dictionary.set_Item("mailId", (object)_mailID);
			dictionary.set_Item("isGet", (object)_isGet);
			dictionary.set_Item("index", (object)_index);
			dictionary.set_Item("remainDays", (object)_remainDays);
			if (!_isRead)
			{
				dictionary.set_Item("canDes", (object)true);
			}
			else
			{
				dictionary.set_Item("canDes", (object)false);
			}
			_callback(dictionary);
		}
	}

	private void RefreshUIStateWhenHasRead(bool hasRead)
	{
		MailRedPoint.SetActive(!hasRead);
		NoRes.SetActive(string.IsNullOrEmpty(_res));
		if (string.IsNullOrEmpty(_res))
		{
			WMResourcesHelper.LoadSpriteToImage(NoRes.GetComponent<Image>(), "Mails", (!hasRead) ? "yj-tb1" : "yj-tb2");
		}
	}

	public void ShowMapInfoHaveGotMask()
	{
		MapInfoGetMask.SetActive(value: true);
	}
}
