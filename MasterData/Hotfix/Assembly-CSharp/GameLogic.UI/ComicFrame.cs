using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.UI;

public class ComicFrame : MonoBehaviour
{
	public static readonly string NAME_MODEL_NECK_NODE = "Bip001 Neck";

	public ComicPage uPage;

	public RawImage uImage_mask;

	public UIMaskGroup uMaskGroup;

	public RawImage uImage_rim;

	public RawImage uImage_bg;

	public Transform uTrans_neckPosition;

	public RawImage uImage_char;

	public Transform uTrans_dialog;

	public RawImage uImage_dialogBg;

	public Text uText_dialogText;

	[SerializeField]
	public List<ComicFrameAddOnImage> ListAddOnImage = new List<ComicFrameAddOnImage>();

	[SerializeField]
	public List<ComicFrameAddEffect> ListAddEffect = new List<ComicFrameAddEffect>();

	public int ModelId;

	public string ModelAnimation = string.Empty;

	public string ModelEmotion = string.Empty;

	public bool UseMouseSpeak = true;

	public Vector3 ModelOffset_posToNeck = Vector3.zero;

	public Quaternion ModelOffset_rot = Quaternion.identity;

	public float ModelCameraFov = 10f;

	public Quaternion ModelLight_rot = Quaternion.identity;

	public float ModelLight_intensity = 1f;

	public Color ModelLight_color = Color.white;

	public string wwiseVoiceName = "";

	public string wwiseSeName = "";

	public string LightParam = "";

	public bool dialogUseMask = true;

	public float FrameBeginTime = -1f;

	private CanvasGroup _canvasGroup;

	private string _playingVoiceName = string.Empty;

	private uint _playingVoiceId;

	private bool _inited;

	public static ComicFrame CreateNew(ComicPage mo_page)
	{
		ComicFrame result = null;
		_ = mo_page == null;
		return result;
	}

	private void Awake()
	{
		_canvasGroup = gameObject.SafeAddComponent<CanvasGroup>();
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child != _canvasGroup.transform)
			{
				list.Add(child);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			list.get_Item(j).SetParent(_canvasGroup.transform, worldPositionStays: false);
		}
		for (int k = 0; k < ListAddOnImage.Count; k++)
		{
			if (ListAddOnImage.get_Item(k).ShowDelay > 0f)
			{
				ListAddOnImage.get_Item(k).uImage.transform.parent = transform;
				ListAddOnImage.get_Item(k).uImage.gameObject.SetActive(value: false);
			}
			else
			{
				ListAddOnImage.get_Item(k).uImage.gameObject.SetActive(value: true);
			}
		}
	}

	private void OnEnable()
	{
		if (!_inited)
		{
			return;
		}
		if (Application.isPlaying && uText_dialogText != null && !uText_dialogText.text.IsNullOrEmpty())
		{
			string[] array = uText_dialogText.text.Split('|');
			if (array.Length == 2)
			{
				int playerSex = GLMisc.GetPlayerSex();
				uText_dialogText.text = ((playerSex == 0) ? array[0] : array[1]);
			}
		}
		if (!wwiseVoiceName.IsNullOrEmpty())
		{
			string[] strs = wwiseVoiceName.Split(';');
			float time = 0f;
			if (strs.Length > 1)
			{
				time = strs[1].ToFloat();
			}
			if (strs.Length != 0)
			{
				GameTimer.Create(strs[0], time, null, () =>
				{
					if (MonoSingleton<WwiseAudioMgr>.Valid())
					{
						_playingVoiceId = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Voice/" + strs[0], callBackPlaySuccess);
						if (_playingVoiceId != 0)
						{
							_playingVoiceName = strs[0];
						}
					}
				});
			}
		}
		if (!wwiseSeName.IsNullOrEmpty())
		{
			string[] strs2 = wwiseSeName.Split(';');
			float time2 = 0f;
			if (strs2.Length > 1)
			{
				time2 = strs2[1].ToFloat();
			}
			if (strs2.Length != 0)
			{
				GameTimer.Create(strs2[0], time2, null, () =>
				{
					if (MonoSingleton<WwiseAudioMgr>.Valid())
					{
						MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_Story/" + strs2[0]);
					}
				});
			}
		}
		if (!LightParam.IsNullOrEmpty())
		{
			cuLight.Execute(LightParam);
		}
		if (uText_dialogText.text.IsNullOrEmpty() && uImage_dialogBg.texture == null)
		{
			uTrans_dialog.gameObject.SetActive(value: false);
		}
		if (MonoSingleton<VGMain>.Valid())
		{
			MonoSingleton<VGMain>.Get().Purge(unloadUnusedResources: true, null);
		}
	}

	private void OnDisable()
	{
		if (_playingVoiceId != 0)
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_stop(_playingVoiceId);
			}
			_playingVoiceId = 0u;
		}
	}

	private void Update()
	{
		if (!(FrameBeginTime >= 0f))
		{
			return;
		}
		for (int i = 0; i < ListAddOnImage.Count; i++)
		{
			if (!ListAddOnImage.get_Item(i).uImage.gameObject.activeSelf && Time.time - FrameBeginTime > ListAddOnImage.get_Item(i).ShowDelay)
			{
				ListAddOnImage.get_Item(i).uImage.gameObject.SetActive(value: true);
			}
		}
	}

	public void Init()
	{
		_inited = true;
	}

	public void SetAlpha(float in_alpha)
	{
		if (_canvasGroup != null)
		{
			_canvasGroup.alpha = Mathf.Clamp01(in_alpha);
		}
	}

	public void Rename(int in_index)
	{
		gameObject.name = ComicPage.NAME_FRAME_PREFIX + (in_index + 1);
		uMaskGroup.maskID = 101 + in_index;
	}

	public void RefreshModel(ComicFrame mo_mono)
	{
		if (!(uPage == null))
		{
			uPage.SetModelImage(this);
		}
	}

	public void RefreshTextParam()
	{
	}

	private void callBackPlaySuccess(uint in_idNoUse, float length)
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			float num = MonoSingleton<WwiseAudioMgr>.Get().PlayingEventDuration_get(_playingVoiceName);
			if (num > 0f)
			{
				Singleton<SignalManager>.Get().Find<Signal_Scenario__talkTimeChange>()?.Invoke(num);
			}
			_playingVoiceName = string.Empty;
		}
	}
}
