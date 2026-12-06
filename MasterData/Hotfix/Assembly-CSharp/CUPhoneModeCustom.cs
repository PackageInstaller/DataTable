using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

public class CUPhoneModeCustom : MonoBehaviour
{
	private static readonly string _PATH_ICON_BG = "Naninovel/Backgrounds/PhoneCharacter/";

	private static readonly string _OPEN_ANIM = "OpenAnim";

	private static readonly string _SHOW_CONTENT = "ShowContent";

	private static readonly string _TIP_SHAKE = "TipShake";

	private static readonly string _CLOSE_ANIM = "CloseAnim";

	private static readonly string _POINT_APPEAR = "PointAppear";

	[Header("手机聊天组件")]
	public Component_Phone ComponentPhone;

	[Header("聊天内容")]
	public RectTransform uiRect_content;

	[Header("群聊名称")]
	public Text uiText_titleName;

	[Header("点击下一条按钮")]
	public GameObject uiObj_continue;

	public GameObject uiObj_continue2;

	[Header("点点信息")]
	public RectTransform uiObj_pointTalk;

	public Image uiImage_pointIcon;

	public Text uiText_pointName;

	[Header("高斯模糊背景")]
	public RawImage uiRawImage_blur;

	[Header("内容节点")]
	public GameObject uiObj_tweenNode;

	public GameObject uiObj_contentNode;

	public RectTransform uiRect_scrollView;

	[Header("历史记录节点")]
	public GameObject uiObj_history;

	[Header("结束标志")]
	public GameObject uiObj_end;

	private int _phoneIndex;

	private List<GameData_PhoneModeContent> _phoneModeContents = new List<GameData_PhoneModeContent>();

	private GameData_PhoneModeContent _lastPhoneModeContent;

	private List<Component_Phone> _componentPhones = new List<Component_Phone>();

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__EnterCUPhone>(CallBack_SetPhoneIndex);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__EnterCUPhone>(CallBack_SetPhoneIndex);
	}

	private void DoBlur()
	{
		Camera camera = null;
		if (transform.parent != null && transform.parent.parent != null)
		{
			camera = transform.parent.parent.Find("CameraManager").GetChild(0).GetChild(0)
				.GetComponent<Camera>();
		}
		if (camera != null)
		{
			uiRawImage_blur.texture = GLMisc.GetNaniUIScreenShotTexture(2, camera);
		}
	}

	private void CallBack_SetPhoneIndex(int phoneIndex)
	{
		for (int i = 0; i < _componentPhones.Count; i++)
		{
			UnityEngine.Object.Destroy(_componentPhones.get_Item(i).gameObject);
		}
		_componentPhones.Clear();
		uiRect_content.anchoredPosition = new Vector2(uiRect_content.anchoredPosition.x, 0f);
		DataMisc.GetPhoneContent(phoneIndex, out var gameDataPhoneMode, out _phoneModeContents);
		if (gameDataPhoneMode != null)
		{
			uiText_titleName.text = gameDataPhoneMode.chatName;
		}
		else
		{
			Debug.LogError("phoneIndex not found: " + phoneIndex);
		}
		GLMisc.SetActive(uiObj_end, in_enable: false);
		GLMisc.SetActive(uiObj_tweenNode, in_enable: true);
		GLMisc.SetActive(uiObj_contentNode, in_enable: false);
		GLMisc.SetActive(uiObj_history, in_enable: false);
		_phoneIndex = 0;
		DoBlur();
		ShowAnim();
	}

	private void ShowAnim()
	{
		PlayAnim(_OPEN_ANIM);
	}

	public void Anim_OpenAnimEnd()
	{
		PlayAnim(_TIP_SHAKE);
	}

	public void Anim_ShowContentEnd()
	{
	}

	public void Anim_CloseAnimEnd()
	{
		GetComponent<CUPhonePanel>().Hide();
	}

	public void CB_ShowContent()
	{
		GLMisc.SetActive(uiObj_tweenNode, in_enable: false);
		GLMisc.SetActive(uiObj_contentNode, in_enable: true);
		CreateCommonChat(_phoneModeContents.get_Item(0));
		PlayAnim(_SHOW_CONTENT);
	}

	private void CreateCommonChat(GameData_PhoneModeContent phoneModeContent, int selectIndex = 1)
	{
		CreatePhoneComponent(phoneModeContent);
		GenerateNext(phoneModeContent, selectIndex);
	}

	private void CreatePhoneComponent(GameData_PhoneModeContent phoneModeContent)
	{
		CanvasGroup pointAlpha = uiObj_pointTalk.GetComponent<CanvasGroup>();
		pointAlpha.alpha = 1f;
		DOTween.To(() => pointAlpha.alpha, (float a) =>
		{
			pointAlpha.alpha = a;
		}, 0f, 0.2f).OnComplete(() =>
		{
			GLMisc.SetActive(uiObj_pointTalk, in_enable: false);
		});
		_lastPhoneModeContent = null;
		Component_Phone component_Phone = UnityEngine.Object.Instantiate(ComponentPhone, uiRect_content);
		RectTransform midRect = component_Phone.GetComponent<RectTransform>();
		if (midRect != null)
		{
			midRect.anchoredPosition = new Vector2(midRect.anchoredPosition.x, -150 - 200 * _phoneIndex);
		}
		GLMisc.SetActive(uiObj_history, phoneModeContent.finalHistory == 1);
		if (phoneModeContent.chatType == 2)
		{
			GLMisc.SetActive(uiObj_continue, in_enable: true);
			GLMisc.SetActive(uiObj_continue2, in_enable: false);
			component_Phone.RefreshData(phoneModeContent, (int index) =>
			{
				GenerateNext(phoneModeContent, index);
				CB_ClickNext();
			});
		}
		else
		{
			GLMisc.SetActive(uiObj_continue, in_enable: false);
			GLMisc.SetActive(uiObj_continue2, in_enable: true);
			component_Phone.RefreshData(phoneModeContent);
			Vector2 anchoredPosition = midRect.anchoredPosition;
			CanvasGroup canvasG = component_Phone.GetComponent<CanvasGroup>();
			if (canvasG != null)
			{
				canvasG.alpha = 0f;
				DOTween.To(() => canvasG.alpha, (float a) =>
				{
					canvasG.alpha = a;
				}, 1f, 0.5f);
			}
			anchoredPosition = new Vector2(anchoredPosition.x - 570f, anchoredPosition.y);
			midRect.anchoredPosition = anchoredPosition;
			DOTween.To(() => midRect.anchoredPosition, (Vector2 a) =>
			{
				midRect.anchoredPosition = a;
			}, new Vector2(anchoredPosition.x + 570f, anchoredPosition.y), 0.5f);
		}
		component_Phone.name = "PhoneComponent" + _phoneIndex;
		_componentPhones.Add(component_Phone);
		_phoneIndex++;
	}

	private void GenerateNext(GameData_PhoneModeContent phoneModeContent, int selectIndex = 1)
	{
		int nextChat = 0;
		if (phoneModeContent.nextChat == "end")
		{
			if (phoneModeContent.finalHistory == 1)
			{
				GLMisc.SetActive(uiObj_end, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_end, in_enable: true);
			}
			return;
		}
		if (phoneModeContent.nextChat == "")
		{
			nextChat = phoneModeContent.ID + 1;
		}
		else
		{
			string[] array = phoneModeContent.nextChat.Split('|');
			if (array.Length == 1)
			{
				nextChat = Convert.ToInt32(array[0]);
			}
			else if (array.Length == 2)
			{
				nextChat = Convert.ToInt32(array[selectIndex - 1]);
			}
			else if (array.Length == 3)
			{
				nextChat = Convert.ToInt32(array[selectIndex - 1]);
			}
		}
		using (IEnumerator<GameData_PhoneModeContent> enumerator = _phoneModeContents.Where((GameData_PhoneModeContent t) => t.ID == nextChat).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				GameData_PhoneModeContent current = enumerator.Current;
				_lastPhoneModeContent = current;
			}
		}
		if (_lastPhoneModeContent.autoNext == 1)
		{
			Invoke("CB_ClickNext", (float)_lastPhoneModeContent.nextTime / 10f);
		}
		else if (_lastPhoneModeContent.chatType != 2)
		{
			Invoke("ShowPoint", 0.5f);
		}
		SetViewPosition();
	}

	private void ShowPoint()
	{
		if (_lastPhoneModeContent != null)
		{
			GLMisc.SetActive(uiObj_pointTalk, in_enable: true);
			uiObj_pointTalk.anchoredPosition = new Vector2(uiObj_pointTalk.anchoredPosition.x, -150 - 200 * _phoneIndex);
			Sprite sprite = Singleton<AssetsManager>.Get().Load<Sprite>(_PATH_ICON_BG + _lastPhoneModeContent.iconName);
			uiImage_pointIcon.sprite = sprite;
			uiText_pointName.text = _lastPhoneModeContent.buddyName;
			CanvasGroup pointAlpha = uiObj_pointTalk.GetComponent<CanvasGroup>();
			pointAlpha.alpha = 0f;
			DOTween.To(() => pointAlpha.alpha, (float a) =>
			{
				pointAlpha.alpha = a;
			}, 1f, 0.5f);
			PlayAnim(_POINT_APPEAR);
		}
	}

	private void SetViewPosition()
	{
		uiRect_scrollView.sizeDelta = new Vector2(318f, 300 + 200 * _phoneIndex);
		DOTween.To(() => uiRect_scrollView.anchoredPosition, (Vector2 a) =>
		{
			uiRect_scrollView.anchoredPosition = a;
		}, new Vector2(uiRect_scrollView.anchoredPosition.x, (_phoneIndex > 5) ? (200 * (_phoneIndex - 5) + 60) : 0), 0.5f);
	}

	public void CB_ClickNext()
	{
		if (_lastPhoneModeContent == null)
		{
			PlayAnim(_CLOSE_ANIM);
			GLMisc.SetActive(uiObj_continue, in_enable: false);
			GLMisc.SetActive(uiObj_continue2, in_enable: false);
		}
		else if (_lastPhoneModeContent.chatType == 1)
		{
			CreateCommonChat(_lastPhoneModeContent);
		}
		else if (_lastPhoneModeContent.chatType == 2)
		{
			CreatePhoneComponent(_lastPhoneModeContent);
		}
	}

	public void CB_ClickHistory()
	{
		DOTween.To(() => uiRect_scrollView.anchoredPosition, (Vector2 a) =>
		{
			uiRect_scrollView.anchoredPosition = a;
		}, new Vector2(uiRect_scrollView.anchoredPosition.x, 0f), 0.5f);
		GLMisc.SetActive(uiObj_history, in_enable: false);
		if (_lastPhoneModeContent == null)
		{
			GLMisc.SetActive(uiObj_end, in_enable: true);
		}
	}

	private void PlayAnim(string animName)
	{
		Animator component = GetComponent<Animator>();
		if (!(component == null))
		{
			component.Play(animName, 1, 0f);
		}
	}
}
