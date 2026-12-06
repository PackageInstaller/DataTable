using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MusicFileSceneCtrl : WMBaseScene
{
	public RawImage BG;

	public Text AlbumName;

	public Text AlubmEnglishName;

	public Text AlubmDesc;

	public Text SingleNumber;

	public Text SingleName;

	public GameObject AlbumPanel;

	public Transform Group;

	public WMScrollViewExtras ScrollViewExtras;

	public GameObject SinglePanel;

	public Transform SingleGroup;

	private List<MusicAlbumItemCtrl> _albumDic = new List<MusicAlbumItemCtrl>();

	private UIItemPoolComponent<MusicSingleItemCtrl> _singlePool;

	private Dictionary<int, MusicSingleItemCtrl> _singleDic = new Dictionary<int, MusicSingleItemCtrl>();

	private int _selectIndex;

	private bool _isAlbum = true;

	private bool _isDrag;

	private Dictionary<string, WwiseDicInit.SoundConfigXML> _SoundConfig = WwiseDicInit.configs;

	private int _lastSelectId = -1;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicAlbumConfig = LogicCache.DicAlbumConfig;
		int num = 0;
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item2 in dicAlbumConfig)
		{
			IReadOnlyDictionary<string, string> value = item2.Value;
			int id = int.Parse(value.get_Item("id"));
			MusicAlbumItemCtrl item = MusicAlbumItemCtrl.GetItem(Group);
			item.Init(num, id, value.get_Item("bg"), EnterAlbum);
			_albumDic.Add(item);
			num++;
		}
		ScrollViewExtras.Init(OnDragStart, OnDragEnd, null, null, null, _selectIndex);
		_isAlbum = true;
	}

	private void Awake()
	{
		_singlePool = new UIItemPoolComponent<MusicSingleItemCtrl>();
		_singlePool.Init(CreateSingle, HideSingle);
	}

	private void OnDestroy()
	{
		_singlePool.Clear();
	}

	private MusicSingleItemCtrl CreateSingle()
	{
		return MusicSingleItemCtrl.Show(SingleGroup);
	}

	private void HideSingle(MusicSingleItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	private void OnDragStart()
	{
		_isDrag = true;
		_albumDic.get_Item(_selectIndex).HideMask();
	}

	private void OnDragEnd(int index)
	{
		_isDrag = false;
		_selectIndex = index;
		RefreshAlbumInfo();
	}

	private void RefreshAlbumInfo()
	{
		int albumId = _albumDic.get_Item(_selectIndex).GetAlbumId();
		_albumDic.get_Item(_selectIndex).ShowMask();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAlbumConfig.get_Item(albumId);
		AlbumName.text = readOnlyDictionary.get_Item("name");
		AlubmEnglishName.text = readOnlyDictionary.get_Item("english_name");
		AlubmDesc.text = readOnlyDictionary.get_Item("desc");
		RectTransform component = AlubmEnglishName.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, AlubmEnglishName.preferredWidth);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
	}

	private void EnterAlbum(int index)
	{
		if (_isDrag)
		{
			return;
		}
		if (index == _selectIndex)
		{
			if (_albumDic.get_Item(_selectIndex).GetCDShow())
			{
				ShowSinglePanel();
			}
		}
		else
		{
			ScrollViewExtras.AutoScrollToIndex(index);
		}
	}

	private void ShowSinglePanel()
	{
		AlbumPanel.SetActive(value: false);
		AlubmDesc.gameObject.SetActive(value: false);
		SinglePanel.SetActive(value: true);
		SingleName.gameObject.SetActive(value: true);
		SingleNumber.gameObject.SetActive(value: true);
		WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/FileScene/ui-lsdc-2j-bg.png", (Texture tex) =>
		{
		});
		_isAlbum = false;
		foreach (KeyValuePair<int, MusicSingleItemCtrl> item in _singleDic)
		{
			_singlePool.HideObject(item.Value);
		}
		_singleDic.Clear();
		int albumId = _albumDic.get_Item(_selectIndex).GetAlbumId();
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicSignleListConfig.get_Item(albumId.ToString());
		for (int num = 0; num < list.Count; num++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(num);
			string key = readOnlyDictionary.get_Item("path") + "_Mes_Play";
			string key2 = readOnlyDictionary.get_Item("path") + "_Play";
			if (!_SoundConfig.ContainsKey(key) || !_SoundConfig.ContainsKey(key2))
			{
				AlertManager.ShowMini("Not Find BGM");
				continue;
			}
			float length = _SoundConfig.get_Item(key).Length;
			MusicSingleItemCtrl musicSingleItemCtrl = _singlePool.GetObject();
			musicSingleItemCtrl.transform.SetAsLastSibling();
			musicSingleItemCtrl.Init(int.Parse(readOnlyDictionary.get_Item("id")), int.Parse(readOnlyDictionary.get_Item("index")), readOnlyDictionary.get_Item("name"), length, _SoundConfig.get_Item(key2), OnClickSingle);
			_singleDic.Add(int.Parse(readOnlyDictionary.get_Item("id")), musicSingleItemCtrl);
		}
	}

	private void OnClickSingle(int id)
	{
		if (_lastSelectId != id)
		{
			if (_lastSelectId != -1)
			{
				_singleDic.get_Item(_lastSelectId).ChancleSelect();
			}
			_lastSelectId = id;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSignleConfig.get_Item(_lastSelectId);
			SingleNumber.text = int.Parse(readOnlyDictionary.get_Item("index")).ToString("000");
			SingleName.text = _singleDic.get_Item(_lastSelectId).GetName();
		}
	}

	public void OnClickReturn()
	{
		if (!_isAlbum)
		{
			AlbumPanel.SetActive(value: true);
			AlubmDesc.gameObject.SetActive(value: true);
			SinglePanel.SetActive(value: false);
			SingleName.gameObject.SetActive(value: false);
			SingleName.text = string.Empty;
			SingleNumber.gameObject.SetActive(value: false);
			SingleNumber.text = string.Empty;
			WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/FileScene/ui-lsdc-bg.png", (Texture tex) =>
			{
			});
			_isAlbum = true;
			_lastSelectId = -1;
			GameAudioManger.Inst.PlayBGM();
		}
		else
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.ReturnScene(sceneData.objParam);
		}
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}
