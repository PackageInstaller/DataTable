using UnityEngine;
using UnityEngine.UI;

public class BossChaterItemCtrl : HotBehaviour
{
	public RawImage BossImage;

	public GameObject Lock;

	private int _bossId;

	private int _showCount;

	private bool _isLock;

	public static BossChaterItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/BossChallenge/BossChaterItem", -1, string.Empty).GetHotComponent<BossChaterItemCtrl>();
	}

	public void Init(int bossId, int showCount)
	{
		_bossId = bossId;
		_showCount = showCount;
		_isLock = false;
		Lock.SetActive(value: false);
		GetComponent<WmCommonButton>().onClick.AddListener(OnClickBossChapterItem);
		string text = LogicCache.DicBossChapterInfos.get_Item(bossId).get_Item("boss_image_path");
		WMClientLanguage.SetLanguageTexture(BossImage, "Textures/BossChallenge/" + text + ".png", (Texture tex) =>
		{
			BossImage.SetNativeSize();
		});
	}

	public void OnClickBossChapterItem()
	{
		if (!_isLock)
		{
			WMSceneManager.inst.Forward(Scenes.SelectBossMapScene, _bossId + "_" + _showCount + "_" + 0);
		}
	}

	public void ShowLock(bool isLock)
	{
		_isLock = isLock;
		Lock.SetActive(_isLock);
	}
}
