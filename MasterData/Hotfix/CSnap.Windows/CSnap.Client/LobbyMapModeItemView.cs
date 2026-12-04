using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class LobbyMapModeItemView : AUILoopCell
{
	[SerializeField]
	public UITextMeshPro txtMapName;

	[SerializeField]
	public RawImage rawimgMap;

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index < 0 || index >= dataList.Count)
		{
			return;
		}
		Tables tables = PbConfigManager.GetTables();
		int key = (int)dataList.get_Item(index);
		SceneGameModeConfig sceneGameModeConfig = tables.TbGameModesConfig.Get(key);
		if (sceneGameModeConfig != null)
		{
			txtMapName.SetTBText(sceneGameModeConfig.SceneName);
			BaseSceneConfig baseSceneConfig = sceneGameModeConfig.GetBaseSceneConfig();
			if (baseSceneConfig != null)
			{
				Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(baseSceneConfig.SceneMap);
				rawimgMap.texture = texture;
			}
		}
	}
}
