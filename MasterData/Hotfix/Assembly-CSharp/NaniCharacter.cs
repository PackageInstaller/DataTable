using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GenericCharacterBehaviour))]
[ExecuteInEditMode]
public class NaniCharacter : MonoBehaviour
{
	public static readonly string PREFIX_NANI_CHARACTER = "NaniChar";

	private static readonly float _VISIBILITY_FADE_SECONDS = 0.3f;

	public static readonly Color BODDY_GREY = new Color(100f / 255f, 100f / 255f, 100f / 255f).Gamma();

	public int ModelId;

	public RawImage CharTexture;

	private ModelImageMgr.ModelRoot _mr;

	private GameData_Model _dataM;

	private GameData_ModelImage _dataMI;

	private float _fadeBeginTime;

	private float _fadeFrom;

	private float _fadeTo;

	private string _naniName = "";

	private Transform _handUpTrans;

	private bool _firstActionPlayed;

	private void Awake()
	{
		_mr = null;
		_dataM = null;
		_dataMI = null;
		_fadeBeginTime = 0f;
		_fadeFrom = 0f;
		_fadeTo = 0f;
		_handUpTrans = null;
		GenericCharacterBehaviour component = gameObject.GetComponent<GenericCharacterBehaviour>();
		if (component != null)
		{
			component.OnVisibilityChanged += OnVisibilityChange;
			_dataM = Singleton<DataHub>.Get().GetData<GameData_Model>(ModelId);
			if (_dataM != null)
			{
				_dataMI = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(_dataM.modelImageDialog);
			}
			if (CharTexture != null)
			{
				CharTexture.color = new Color(1f, 1f, 1f, 0f);
				Canvas component2 = CharTexture.transform.parent.GetComponent<Canvas>();
				if (component2 != null)
				{
					ICameraManager service = Engine.GetService<ICameraManager>();
					if (service != null && service.Camera != null)
					{
						component2.worldCamera = service.Camera;
					}
				}
			}
		}
		_naniName = gameObject.name.Replace("(Clone)", "");
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__changeCharacterAnimation>(sig_changeCharacterAnim);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__changeCharacterEmotion>(sig_changeCharacterEmotion);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__queueCharacterAnimation>(sig_queueCharacterAnim);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__talkEmotion>(sig_playTalkContent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__setAllCharacterShow>(sig_setAllCharacterShow);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__resetCharacterFadeOut>(sig_resetCharacterFadeOut);
		CanvasScaler componentInChildren = GetComponentInChildren<CanvasScaler>();
		if (componentInChildren != null)
		{
			componentInChildren.referenceResolution = new Vector2(GUIRoot.BASE_PIXEL_X, GUIRoot.BASE_PIXEL_Y_MAX);
			componentInChildren.matchWidthOrHeight = 1f;
		}
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__changeCharacterAnimation>(sig_changeCharacterAnim);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__changeCharacterEmotion>(sig_changeCharacterEmotion);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__queueCharacterAnimation>(sig_queueCharacterAnim);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__talkEmotion>(sig_playTalkContent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__setAllCharacterShow>(sig_setAllCharacterShow);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__resetCharacterFadeOut>(sig_resetCharacterFadeOut);
		GenericCharacterBehaviour component = gameObject.GetComponent<GenericCharacterBehaviour>();
		if (component != null)
		{
			component.OnVisibilityChanged -= OnVisibilityChange;
		}
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
	}

	private void LateUpdate()
	{
		if (CharTexture == null)
		{
			return;
		}
		if (transform.parent != null)
		{
			if (CharTexture.transform.position != transform.parent.position)
			{
				CharTexture.transform.position = transform.parent.position;
			}
			if (_mr != null && _mr.mi != null && _mr.mi.model != null && _mr.mi.model.transform.localRotation != transform.parent.localRotation)
			{
				_mr.mi.model.transform.localRotation = transform.parent.localRotation;
			}
			if (_mr != null && _mr.mi != null && _mr.mi.model != null && _handUpTrans != null)
			{
				Vector2 modelNodeScreenPosition = MonoSingleton<ModelImageMgr>.Get().GetModelNodeScreenPosition(_handUpTrans);
				Singleton<SignalManager>.Get().Find<Signal_Scenario__setBubblePosi>()?.Invoke(_naniName, modelNodeScreenPosition);
			}
		}
		if (_fadeBeginTime == 0f)
		{
			return;
		}
		float num = (Time.time - _fadeBeginTime) / _VISIBILITY_FADE_SECONDS;
		if (num >= 1f)
		{
			_fadeBeginTime = 0f;
			CharTexture.color = new Color(CharTexture.color.r, CharTexture.color.g, CharTexture.color.b, Mathf.LinearToGammaSpace(_fadeTo));
			if (_fadeTo == 0f && _mr != null)
			{
				CharTexture.texture = null;
				MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
				_mr = null;
			}
		}
		else
		{
			CharTexture.color = new Color(CharTexture.color.r, CharTexture.color.g, CharTexture.color.b, Mathf.LinearToGammaSpace(Mathf.Lerp(_fadeFrom, _fadeTo, num)));
		}
	}

	public void OnVisibilityChange(bool in_visiable)
	{
		if (CharTexture == null || _dataM == null || _dataMI == null)
		{
			return;
		}
		if (!in_visiable)
		{
			if (!CharTexture.color.a.AlmostSame(0f))
			{
				_fadeBeginTime = Time.time;
				_fadeFrom = CharTexture.color.a;
				_fadeTo = 0f;
			}
			else
			{
				_fadeBeginTime = 0f;
			}
		}
		else if (!CharTexture.color.a.AlmostSame(1f))
		{
			_fadeBeginTime = Time.time;
			_fadeFrom = CharTexture.color.a;
			_fadeTo = 1f;
			if (_mr != null)
			{
				return;
			}
			float num = (float)Screen.height / 2340f;
			Rect rect = CharTexture.rectTransform.rect;
			float num2 = rect.width * num;
			float num3 = rect.height * num;
			_mr = MonoSingleton<ModelImageMgr>.Get().RefreshMI(_dataMI, ModelId, PREFIX_NANI_CHARACTER + name_localization(), PREFIX_NANI_CHARACTER, ModelType.Show, (int)num2, (int)num3, (bool stage) =>
			{
				if (!stage)
				{
					MonoSingleton<ModelImageMgr>.Get().SetModelImageConvert2SRGB(active: true);
				}
			});
			set_handTransform();
			if (_mr != null && _mr.mi != null && _mr.mi.model != null)
			{
				CharTexture.texture = _mr.mi.tex;
				if (!string.IsNullOrEmpty(_dataM.stageAction))
				{
					_mr.mi.model.PlayStageAction(_dataM.stageAction);
				}
			}
		}
		else
		{
			_fadeBeginTime = 0f;
		}
	}

	private void set_handTransform()
	{
		GameObject gameObject = _mr?.mi?.model.gameObject;
		if (gameObject != null)
		{
			_handUpTrans = find_childNode(gameObject.transform, "Bip001 HeadNub");
		}
	}

	private void sig_resetCharacterFadeOut(int id)
	{
		if (!(CharTexture == null) && _dataM != null && _dataMI != null)
		{
			_fadeFrom = Mathf.Min(0.1f, CharTexture.color.a);
		}
	}

	private void sig_playTalkContent(string in_charname, string in_talkcontent, float in_relateVoiceLength)
	{
		float a = CharTexture.color.a;
		string text = name_localization();
		bool flag = in_charname != text;
		if (cuGrayCharacter.GrayCharacterName.Contains(text))
		{
			flag = true;
		}
		if (cuHighlightCharacter.HighlightCharacterName.Contains(text))
		{
			flag = false;
		}
		Canvas componentInChildren = transform.GetComponentInChildren<Canvas>();
		if (flag)
		{
			CharTexture.color = new Color(BODDY_GREY.r, BODDY_GREY.g, BODDY_GREY.b, a).Gamma();
			if (componentInChildren != null)
			{
				componentInChildren.sortingOrder = 0;
			}
		}
		else
		{
			CharTexture.color = new Color(1f, 1f, 1f, a);
			if (componentInChildren != null)
			{
				componentInChildren.sortingOrder = 1;
			}
		}
	}

	private Transform find_childNode(Transform parent, string child)
	{
		Transform transform = parent.Find(child);
		if (transform != null)
		{
			return transform;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			transform = find_childNode(parent.GetChild(i), child);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private string name_localization()
	{
		if (_dataM != null)
		{
			return _dataM.actor;
		}
		return "";
	}

	private string name_ori()
	{
		return gameObject.name.Replace("(Clone)", "");
	}

	private void sig_changeCharacterAnim(string in_charName, string in_actionName, bool in_loop, float in_cross)
	{
		if (in_charName == name_localization() && _mr != null && _mr.mi != null && _mr.mi.model != null)
		{
			_mr.mi.model.PlayAnimation(in_actionName, in_loop, in_cross);
			if (!_firstActionPlayed)
			{
				_firstActionPlayed = true;
				_mr.mi.model.ModelUpdate(0f, 0f);
			}
		}
	}

	private void sig_setAllCharacterShow(bool in_show)
	{
		CharTexture.gameObject.SetActive(in_show);
	}

	private void sig_queueCharacterAnim(string in_charName, string in_animNames)
	{
		int num = 0;
		int num2 = 0;
		if (!(in_charName == name_ori()) || _mr == null || _mr.mi == null || !(_mr.mi.model != null) || in_animNames.IsNullOrEmpty())
		{
			return;
		}
		string[] array = in_animNames.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].IsNullOrEmpty())
			{
				continue;
			}
			string[] array2 = array[i].Split(';');
			string animationName = array2[0];
			float result = 0f;
			bool loop = true;
			bool flag = false;
			if (array2.Length > 1 && !array2[1].IsNullOrEmpty())
			{
				float.TryParse(array2[1], out result);
			}
			if (array2.Length > 2 && !array2[2].IsNullOrEmpty())
			{
				loop = array2[2] == "1";
			}
			if (array2.Length > 3 && !array2[3].IsNullOrEmpty())
			{
				flag = array2[3] == "1";
			}
			if (flag)
			{
				num2++;
				if (num2 == 1)
				{
					_mr.mi.model.PlayAnimation(animationName, loop, result, 0f, AnimationLayer.Emotion);
				}
				else
				{
					_mr.mi.model.PlayAnimationQueue(animationName, loop, result, 0f, AnimationLayer.Emotion);
				}
			}
			else
			{
				num++;
				if (num == 1)
				{
					_mr.mi.model.PlayAnimation(animationName, loop, result);
				}
				else
				{
					_mr.mi.model.PlayAnimationQueue(animationName, loop, result);
				}
			}
		}
	}

	private void sig_changeCharacterEmotion(string in_charName, string in_emotionName, bool in_loop, float in_cross)
	{
		if (in_charName == name_ori() && _mr != null && _mr.mi != null && _mr.mi.model != null)
		{
			_mr.mi.model.PlayAnimation(in_emotionName, in_loop, in_cross, 0f, AnimationLayer.Emotion);
		}
	}
}
