using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MusicAlbumItemCtrl : HotBehaviour
{
	public RawImage BG;

	public RectTransform Move;

	public CanvasGroup MoveCanvas;

	public CanvasGroup Mask;

	public float MaskFadeTime;

	public WmCommonButton Button;

	private CallBackInt _onSelectCallBack;

	private int _index;

	private int _id;

	private bool _isLock;

	private Vector2 _cDPos;

	private bool _isShowCDMask;

	public static MusicAlbumItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/FileScene/MusicAlbumItem.prefab", -1, string.Empty).GetHotComponent<MusicAlbumItemCtrl>();
	}

	private void Awake()
	{
		Button.onClick.AddListener(OnClickItem);
		_cDPos = Move.localPosition;
	}

	private void OnDestroy()
	{
		Button.onClick.RemoveAllListeners();
	}

	public void Init(int index, int id, string path, CallBackInt callBack)
	{
		_index = index;
		_id = id;
		_onSelectCallBack = callBack;
		Mask.alpha = 0f;
		WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/FileScene/" + path + ".png", (Texture tex) =>
		{
			BG.SetNativeSize();
		});
		MoveCanvas.alpha = 0f;
		_isShowCDMask = false;
	}

	public void ShowMask()
	{
		Move.DOAnchorPosY(110f, 0.3f).OnComplete(() =>
		{
			_isShowCDMask = true;
		});
		MoveCanvas.alpha = 1f;
		GameAudioManger.Inst.PlayAudioByName("g_ui_Record_Move_Play");
	}

	public void HideMask()
	{
		Move.DOAnchorPosY(-90f, 0.3f).OnComplete(() =>
		{
			_isShowCDMask = false;
		});
		MoveCanvas.DOFade(0f, 0.3f);
	}

	public void OnClickItem()
	{
		if (_onSelectCallBack != null)
		{
			_onSelectCallBack(_index);
		}
	}

	public int GetAlbumId()
	{
		return _id;
	}

	public bool GetCDShow()
	{
		return _isShowCDMask;
	}
}
