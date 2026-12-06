using System.Collections.Generic;
using System.Diagnostics;
using App.Framework.Source.Resource;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.UI;

namespace GameLogic.UI;

public class ComicPage : MonoBehaviour
{
	public static readonly string NAME_FRAME_PREFIX = "Frm";

	public static readonly int MAX_FRAME_PER_PAGE = 5;

	private static readonly string _PREFIX_MI = "Comic_";

	private static readonly float _INTERVAL_VIEW = 0.3f;

	private static readonly string _NAME_RELEASE_MODEL_IMAGE_TIMER = "ComicPageTimer";

	public List<ComicFrame> ListFrame = new List<ComicFrame>();

	private ModelImageMgr.ModelRoot[] _arrMr = new ModelImageMgr.ModelRoot[MAX_FRAME_PER_PAGE];

	private GameObject _arrEffectRoot;

	private int _stepCounter;

	private float _stepBeginTime = -1f;

	private bool _isViewOver;

	private bool _skipped = true;

	public bool IsViewOver => _isViewOver;

	private void Awake()
	{
		if (Application.isPlaying)
		{
			_stepCounter = 0;
			_stepBeginTime = Time.time;
			_isViewOver = false;
			_skipped = true;
			for (int num = ListFrame.Count - 1; num >= 0; num--)
			{
				if (ListFrame.get_Item(num) == null)
				{
					ListFrame.RemoveAt(num);
				}
			}
			for (int i = 0; i < ListFrame.Count; i++)
			{
				ListFrame.get_Item(i).gameObject.SetActive(value: false);
				ListFrame.get_Item(i).Init();
			}
		}
		CanvasScaler canvasScaler = gameObject.SafeAddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(GUIRoot.BASE_PIXEL_X, GUIRoot.BASE_PIXEL_Y);
		canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
		canvasScaler.matchWidthOrHeight = 0f;
	}

	private void Update()
	{
		if (Application.isPlaying)
		{
			updateComicPageView();
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void Frame_delete(int in_idx)
	{
		if (in_idx >= 0 && in_idx < ListFrame.Count)
		{
			Object.DestroyImmediate(ListFrame.get_Item(in_idx).gameObject, allowDestroyingAssets: true);
			ListFrame.RemoveAt(in_idx);
		}
		renameFrames();
	}

	[Conditional("UNITY_EDITOR")]
	public void Frame_moveUp(ComicFrame in_frame)
	{
		if (!(in_frame == null))
		{
			int num = ListFrame.IndexOf(in_frame);
			if (num > 0)
			{
				ListFrame.RemoveAt(num);
				ListFrame.Insert(num - 1, in_frame);
			}
			renameFrames();
		}
	}

	[Conditional("UNITY_EDITOR")]
	public void Frame_moveDown(ComicFrame in_frame)
	{
		if (!(in_frame == null))
		{
			int num = ListFrame.IndexOf(in_frame);
			if (num >= 0 && num < ListFrame.Count - 1)
			{
				ListFrame.RemoveAt(num);
				ListFrame.Insert(num + 1, in_frame);
			}
			renameFrames();
		}
	}

	public void SetModelImage(ComicFrame mo_frame)
	{
		if (!MonoSingleton<ModelImageMgr>.Valid())
		{
			return;
		}
		mo_frame.FrameBeginTime = Time.time;
		if (_stepCounter >= 0 && _stepCounter < _arrMr.Length && _arrMr[_stepCounter] != null && MonoSingleton<ModelImageMgr>.Valid())
		{
			MonoSingleton<ModelImageMgr>.Get().Freeze(_arrMr[_stepCounter]);
		}
		if (mo_frame == null)
		{
			return;
		}
		int num = ListFrame.IndexOf(mo_frame);
		if (num < 0)
		{
			return;
		}
		GameData_Model data = Singleton<DataHub>.Get().GetData<GameData_Model>(mo_frame.ModelId);
		if (data != null)
		{
			GameData_ModelImage data2 = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(data.modelImageDialog);
			if (data2 != null)
			{
				mo_frame.uImage_char.gameObject.SetActive(value: true);
				mo_frame.uImage_char.rectTransform.sizeDelta = new Vector2((int)GUIRoot.BASE_PIXEL_X, (int)GUIRoot.BASE_PIXEL_Y);
				ModelImageMgr.ModelRoot modelRoot = null;
				if (num < _arrMr.Length && _arrMr[num] != null)
				{
					MonoSingleton<ModelImageMgr>.Get().Release(_arrMr[num]);
				}
				if (_arrEffectRoot != null)
				{
					Object.DestroyImmediate(_arrEffectRoot);
					_arrEffectRoot = null;
				}
				string[] array = null;
				if (!mo_frame.ModelAnimation.IsNullOrEmpty())
				{
					array = mo_frame.ModelAnimation.Split('|');
				}
				modelRoot = MonoSingleton<ModelImageMgr>.Get().RefreshMI(data2, mo_frame.ModelId, _PREFIX_MI + mo_frame.ModelId, "ComicPage", ModelType.Show, (int)GUIRoot.BASE_PIXEL_X, (int)GUIRoot.BASE_PIXEL_Y, (bool stage) =>
				{
					if (!stage)
					{
						MonoSingleton<ModelImageMgr>.Get().SetModelImageConvert2SRGB(active: true);
					}
				});
				_arrMr[num] = modelRoot;
				if (modelRoot == null || modelRoot.mi == null)
				{
					return;
				}
				mo_frame.uImage_char.texture = modelRoot.mi.tex;
				applyModelOffset(mo_frame, modelRoot);
				applyEffectOffset(mo_frame, modelRoot);
				if (!(modelRoot.mi.model != null))
				{
					return;
				}
				modelRoot.mi.model.ClearQueue();
				if (array != null)
				{
					for (int num2 = 0; num2 < array.Length; num2++)
					{
						string text = array[num2];
						bool loop = num2 == array.Length - 1;
						if (num2 == array.Length - 1 && text.Contains("#"))
						{
							loop = false;
							text = text.Replace("#", "");
						}
						if (num2 == 0)
						{
							modelRoot.mi.model.PlayAnimation(text, loop);
						}
						else
						{
							modelRoot.mi.model.PlayAnimationQueue(text, loop);
						}
					}
				}
				if (!mo_frame.ModelEmotion.IsNullOrEmpty())
				{
					modelRoot.mi.model.PlayAnimation(mo_frame.ModelEmotion, loop: false, 0f, 0f, AnimationLayer.Emotion);
				}
				if (!mo_frame.UseMouseSpeak || mo_frame.uText_dialogText.text.IsNullOrEmpty())
				{
					return;
				}
				Transform transform = modelRoot.mi.model.transform.FindChildOfName("face");
				if (transform != null)
				{
					transform.gameObject.SafeAddComponent<BlinkModel>().InitActor(string.Empty);
					float in_relateVoiceLength = 0f;
					if (MonoSingleton<WwiseAudioMgr>.Valid())
					{
						in_relateVoiceLength = MonoSingleton<WwiseAudioMgr>.Get().PlayingEventDuration_get(mo_frame.wwiseVoiceName);
					}
					Singleton<SignalManager>.Get().Find<Signal_Scenario__talkEmotion>()?.Invoke(string.Empty, mo_frame.uText_dialogText.text, in_relateVoiceLength);
				}
				return;
			}
		}
		mo_frame.uImage_char.gameObject.SetActive(value: false);
	}

	public void SaveCurFrame()
	{
	}

	public static Camera GetSceneCamera()
	{
		return null;
	}

	public void ReleaseAllModelImage()
	{
		GameTimer.Clear(_NAME_RELEASE_MODEL_IMAGE_TIMER, ignoreAction: false);
		for (int i = 0; i < ListFrame.Count; i++)
		{
			ListFrame.get_Item(i).uImage_char.texture = null;
		}
		if (MonoSingleton<ModelImageMgr>.Valid())
		{
			for (int j = 0; j < _arrMr.Length; j++)
			{
				if (_arrMr[j] != null)
				{
					MonoSingleton<ModelImageMgr>.Get().Release(_arrMr[j]);
					_arrMr[j] = null;
				}
			}
			MonoSingleton<ModelImageMgr>.Get().RestoreLightParam();
		}
		if (_arrEffectRoot != null)
		{
			Object.DestroyImmediate(_arrEffectRoot);
		}
	}

	private void applyModelOffset(ComicFrame in_frame, ModelImageMgr.ModelRoot in_mr)
	{
		if (!(in_frame == null) && in_mr != null && in_mr.mi != null && !(in_mr.mi.model == null) && !(in_frame.ModelOffset_posToNeck == Vector3.zero) && MonoSingleton<ModelImageMgr>.Valid() && !(MonoSingleton<ModelImageMgr>.Get().modelCamera == null) && !(MonoSingleton<ModelImageMgr>.Get().modelLight == null))
		{
			Camera modelCamera = MonoSingleton<ModelImageMgr>.Get().modelCamera;
			modelCamera.fieldOfView = in_frame.ModelCameraFov;
			MonoSingleton<ModelImageMgr>.Get().modelLight.transform.rotation = in_frame.ModelLight_rot;
			if (in_frame.LightParam.IsNullOrEmpty())
			{
				MonoSingleton<ModelImageMgr>.Get().modelLight.intensity = in_frame.ModelLight_intensity;
				MonoSingleton<ModelImageMgr>.Get().modelLight.color = in_frame.ModelLight_color;
			}
			Transform transform = in_mr.mi.model.transform;
			transform.rotation = in_frame.ModelOffset_rot * modelCamera.transform.rotation;
			Transform transform2 = in_mr.mi.model.transform.FindChildOfName(ComicFrame.NAME_MODEL_NECK_NODE);
			if (transform2 == null)
			{
				transform2 = in_mr.mi.model.transform;
			}
			Vector3 vector = modelCamera.transform.TransformPoint(in_frame.ModelOffset_posToNeck);
			transform.position += vector - transform2.position;
		}
	}

	private void applyEffectOffset(ComicFrame in_frame, ModelImageMgr.ModelRoot in_mr)
	{
		if (in_frame == null || in_frame.ListAddEffect.Count == 0 || in_mr == null || in_mr.mi == null || in_mr.mi.model == null || MonoSingleton<ModelImageMgr>.Get().modelCamera == null)
		{
			return;
		}
		_arrEffectRoot = new GameObject(in_frame.name + "_effects");
		_arrEffectRoot.transform.parent = in_mr.mi.model.transform.parent;
		_arrEffectRoot.transform.position = MonoSingleton<ModelImageMgr>.Get().modelCamera.transform.position - new Vector3(0f, 0f, 10f);
		_arrEffectRoot.layer = 14;
		List<ComicFrameAddEffect> listAddEffect = in_frame.ListAddEffect;
		if (listAddEffect.Count > 0)
		{
			for (int i = 0; i < listAddEffect.Count; i++)
			{
				ComicFrameAddEffect comicFrameAddEffect = listAddEffect.get_Item(i);
				comicFrameAddEffect.InitData(_arrEffectRoot);
				comicFrameAddEffect.PlayEffect();
			}
		}
	}

	private void updateComicPageView()
	{
		if (_stepBeginTime < 0f || _stepCounter >= ListFrame.Count || _isViewOver || !_skipped)
		{
			return;
		}
		float num = (Time.time - _stepBeginTime) / _INTERVAL_VIEW;
		if (num < 1f)
		{
			if (!ListFrame.get_Item(_stepCounter).gameObject.activeSelf)
			{
				ListFrame.get_Item(_stepCounter).gameObject.SetActive(value: true);
				SetModelImage(ListFrame.get_Item(_stepCounter));
			}
			ListFrame.get_Item(_stepCounter).SetAlpha(num);
			return;
		}
		if (!ListFrame.get_Item(_stepCounter).gameObject.activeSelf)
		{
			ListFrame.get_Item(_stepCounter).gameObject.SetActive(value: true);
		}
		ListFrame.get_Item(_stepCounter).SetAlpha(1f);
		if (Input.touchCount <= 0 && !Input.GetMouseButtonDown(0))
		{
			return;
		}
		for (int i = 0; i < ListFrame.get_Item(_stepCounter).ListAddOnImage.Count; i++)
		{
			if (!ListFrame.get_Item(_stepCounter).ListAddOnImage.get_Item(i).uImage.gameObject.activeSelf)
			{
				ListFrame.get_Item(_stepCounter).ListAddOnImage.get_Item(i).uImage.gameObject.SetActive(value: true);
			}
		}
		if (_stepCounter < 0 || _stepCounter >= _arrMr.Length)
		{
			return;
		}
		if (_arrMr[_stepCounter] != null)
		{
			if (!MonoSingleton<ModelImageMgr>.Valid())
			{
				return;
			}
			ModelImageMgr.ModelRoot mr = _arrMr[_stepCounter];
			if (mr.mi == null)
			{
				return;
			}
			Singleton<SignalManager>.Get().Find<Signal_Scenario__stopTalk>()?.Invoke("");
			float time = 0f;
			if (mr.mi.model != null && mr.mi.model.NowAnimationToEndPose())
			{
				time = 0.01f;
			}
			_skipped = false;
			ComicFrame latest = ListFrame.get_Item(_stepCounter);
			GameTimer.Clear(_NAME_RELEASE_MODEL_IMAGE_TIMER, ignoreAction: false);
			GameTimer.Create(_NAME_RELEASE_MODEL_IMAGE_TIMER, time, null, () =>
			{
				SaveCurFrame();
				if (mr != null)
				{
					MonoSingleton<ModelImageMgr>.Get().Render(mr.mi);
					MonoSingleton<ModelImageMgr>.Get().Freeze(mr);
					if (latest.gameObject.activeSelf)
					{
						MonoSingleton<ModelImageMgr>.Get().ScreenShot(mr);
					}
				}
				_skipped = true;
				_stepCounter++;
				_stepBeginTime = Time.time;
				if (_stepCounter >= ListFrame.Count)
				{
					_isViewOver = true;
				}
			});
		}
		else
		{
			SaveCurFrame();
			_skipped = true;
			_stepCounter++;
			_stepBeginTime = Time.time;
			if (_stepCounter >= ListFrame.Count)
			{
				_isViewOver = true;
			}
		}
	}

	private void renameFrames()
	{
		for (int i = 0; i < ListFrame.Count; i++)
		{
			if (ListFrame.get_Item(i) != null)
			{
				ListFrame.get_Item(i).Rename(i);
			}
		}
	}
}
