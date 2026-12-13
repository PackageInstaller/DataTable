using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using CriMana;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class VideoBannerUICtrl : BaseBannerUICtrl
{
	public CommonUtility.VideoFileCheck mVideoCk = new CommonUtility.VideoFileCheck();

	public GameObject m_namePrefabObj;

	public bool m_bPlayStart;

	private ConfigDataCardHeroPreview m_previewCfg;

	[AutoBind("./NameGroup/NameGroup1/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQuality;

	[AutoBind("./NameGroup/NameGroup1/StarGroup/StarBG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starBGRoot;

	[AutoBind("./NameGroup/NameGroup1/StarGroup/Star", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starRoot;

	[AutoBind("./NameGroup/NameGroup1/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goName;

	[AutoBind("./NameGroup/NameGroup1/NameText/WatchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnWatch;

	[AutoBind("./Char/0", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/0/Image", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./UsmGroup/VideoImage", AutoBindAttribute.InitState.NotInit, false)]
	public CriManaMovieControllerForUI m_video;

	[AutoBind("./NameGroup/NameGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nameGroupLocationStateCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnWatch.OnClick.AddListener(OnPreview);
		m_heroWrap.Init(m_staticHeroWrap);
		m_video.loop = false;
	}

	public void Show(ConfigDataCardHeroPreview _1, CardPoolUpType _1)
	{
		gameObject.SetActiveSafely(_1: true);
		m_previewCfg = _1;
		m_heroWrap.SetActor(_1.HeroID, EFlatActorRootType.SelectCard, EFlatActorResourceType.Character, EFlatActorType.Spine);
		m_heroWrap.Play("idle_UIUSM", 0f, _1: true, () =>
		{
		});
		Transform parent = m_heroWrap.transform.parent;
		if ((bool)parent && _1.CardSpineScale != 0)
		{
			parent.localScale = new Vector3((float)_1.CardSpineScale / 100f, (float)_1.CardSpineScale / 100f, 1f);
		}
		if ((bool)parent && _1.MirrorReversal)
		{
			parent.localScale = new Vector3(0f - parent.localScale.x, parent.localScale.y, parent.localScale.z);
		}
		m_heroWrap.transform.localPosition += new Vector3(_1.CardSpineBiasX, _1.CardSpineBiasY, 0f);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.HeroID);
		UIUtility.SetRareImg(m_imgQuality, configDataCharacterInfo.Rarity, configDataCharacterInfo.ID);
		if (!string.IsNullOrEmpty(configDataCharacterInfo.GetCharacterNameImgPath()))
		{
			if (m_namePrefabObj != null)
			{
				Object.DestroyImmediate(m_namePrefabObj);
			}
			GameObject asset = AssetUtility.GetAsset<GameObject>(configDataCharacterInfo.GetCharacterNameImgPath());
			if ((bool)asset)
			{
				m_namePrefabObj = GameObjectInstanteUtil.Instantiate(asset);
				m_namePrefabObj.transform.SetParent(m_goName.transform, worldPositionStays: false);
			}
		}
		m_bPlayStart = false;
		m_nameGroupLocationStateCtrl.SetToUIStateExtra((_1 == CardPoolUpType.CardPoolUpType_GuaranteeSP) ? "Collection" : "Normal");
	}

	public override void OnPreFocus()
	{
		base.OnPreFocus();
	}

	public override void OnPreLostFocus()
	{
		base.OnPreLostFocus();
		EndPlay();
	}

	public override void OnFocus()
	{
		base.OnFocus();
		if (!mbIsPause)
		{
			StartCoroutine(PlayVideoCoroutine());
		}
	}

	public override void OnPause()
	{
		base.OnPause();
		EndPlay();
	}

	private void OnEnable()
	{
		if (m_heroWrap != null)
		{
			m_heroWrap.Play("idle_UIUSM", 0f, _1: true, () =>
			{
			});
		}
	}

	public void Hide()
	{
		EndPlay();
		gameObject.SetActiveSafely(_1: false);
	}

	public void OnPreview()
	{
		OnPreviewChr(m_previewCfg.HeroID);
	}

	public void OnFileGetSuccess(string _1, int _1)
	{
		Debug.Log("OnFileGetSuccess:" + _1 + "_" + _1);
		if (_1 == mVideoCk.FileNameCheck)
		{
			mVideoCk.iRet = _1;
		}
	}

	private IEnumerator PlayVideoCoroutine()
	{
		Debug.LogWarning("PlayVideoCoroutine");
		if (!(m_video == null))
		{
			if (m_video.player.status != Player.Status.Stop)
			{
				StopPlay();
				yield return 1;
			}
			while (m_video.player.status == Player.Status.StopProcessing)
			{
				yield return 1;
			}
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_previewCfg.HeroCardVideo);
			if (configDataCutInVideo != null)
			{
				string videoFilePath = CommonUtility.GetVideoFilePath(configDataCutInVideo.VideoAfter);
				AudioPlayUtility.PlaySoundIndependently(configDataCutInVideo.AudioAfter);
				AudioPlayUtility.PlaySoundIndependently("NonWwiseVideoBegin");
				Debug.LogWarning("StartPlayAudio Call:" + m_video.GetInstanceID());
				Debug.LogWarning("SetVideoFile:" + videoFilePath);
				CommonUtility.ConfigureVideoPlayback(m_video);
				m_video.player.SetFile(null, videoFilePath);
				m_video.Play();
				m_bPlayStart = true;
				Debug.LogWarning("SetVideoFileEnd:" + m_video.player.status);
			}
		}
	}

	public void EndPlay()
	{
		StopAllCoroutines();
		if (PDSDK.Instance != null)
		{
			PDSDK.Instance.EventSingleFileDownloadSuccess -= OnFileGetSuccess;
		}
		StopPlay();
		Debug.LogWarning("EndPlayAudio Call:" + m_video.GetInstanceID());
	}

	private void StopPlay()
	{
		m_video.Stop();
		m_bPlayStart = false;
		AudioPlayUtility.PlaySoundIndependently("NonWwiseVideoStop");
	}

	public override bool IsPlayEnd()
	{
		if (m_bPlayStart && m_video.player.status == Player.Status.PlayEnd)
		{
			return true;
		}
		return false;
	}

	public override void EnableWatch(bool _1)
	{
		m_btnWatch.SetActiveSafely(_1);
	}
}
