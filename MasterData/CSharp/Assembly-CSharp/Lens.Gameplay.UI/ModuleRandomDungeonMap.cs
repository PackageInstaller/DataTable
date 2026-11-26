using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleRandomDungeonMap : UIModule
{
	private const string SCROLL_LIST_BLOCK = "scrollList_block";

	private const string IMG_BOSS_ROOM = "img_bossRoom";

	private const string LOCAL_POS_BOSS_ROOM = "localPos_bossRoom";

	private const string LOCAL_ROT_BOSS_ROOM = "localRot_bossRoom";

	private LListBinderModuleWrap<CellDungeonMapBlock> m_scrollListBlock;

	private LRawImageBinderWrap<string> m_imgBossRoom;

	private RectTransformBinderWrapVector3 m_localPosBossRoom;

	private RectTransformBinderWrapVector3 m_localRotBossRoom;

	private const string TexturePathPrefix = "UI/Texture/MiniMap/RandomDungeon";

	private const float BlockLength = 200f;

	private const int BlockCountPerRow = 4;

	private readonly List<DungeonMapBlockCellData> m_blockItems = new List<DungeonMapBlockCellData>();

	private static readonly List<string> s_emptyPathPrefabs = new List<string>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollListBlock = new LListBinderModuleWrap<CellDungeonMapBlock>("scrollList_block", bind, this);
		m_imgBossRoom = new LRawImageBinderWrap<string>("img_bossRoom", bind);
		m_localPosBossRoom = new RectTransformBinderWrapVector3("localPos_bossRoom", bind);
		m_localRotBossRoom = new RectTransformBinderWrapVector3("localRot_bossRoom", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollListBlock.Dispose();
	}

	public override void Created()
	{
		m_scrollListBlock.SetOnAddAction(OnAddBlock);
	}

	public void InitModule(int randomDungeonId)
	{
		RefreshView(randomDungeonId);
	}

	public void initModule(int randomDungeonId)
	{
		InitModule(randomDungeonId);
	}

	private void RefreshView(int randomDungeonId)
	{
		ResetView();
		TDDungeonRandom data = TDBaseTable<TDDungeonRandomTable, TDDungeonRandom, int>.GetData(randomDungeonId);
		if (data.rowOffset != 0)
		{
			RefreshMainBlocks(data);
			RefreshBossRoom(data);
		}
	}

	private void ResetView()
	{
		m_blockItems.Clear();
		m_scrollListBlock.Count = 0;
		m_imgBossRoom.Value = string.Empty;
		m_localPosBossRoom.Value = Vector3.zero;
		m_localRotBossRoom.Value = Vector3.zero;
	}

	private void RefreshMainBlocks(TDDungeonRandom randomDungeonTpl)
	{
		List<int> pathGroup = GetPathGroup(randomDungeonTpl);
		List<string> list = randomDungeonTpl.pathPrefab ?? s_emptyPathPrefabs;
		int num = 0;
		for (int i = 0; i < pathGroup.Count; i++)
		{
			int num2 = pathGroup.get_Item(i);
			if (num2 > 0)
			{
				string text = ((num < list.Count) ? list.get_Item(num) : string.Empty);
				num++;
				int num3 = i % 4;
				int num4 = i / 4;
				m_blockItems.Add(new DungeonMapBlockCellData
				{
					imgRoad = (string.IsNullOrEmpty(text) ? string.Empty : ("UI/Texture/MiniMap/RandomDungeon/tex_" + text + ".png")),
					localPosRoad = new Vector3(((float)num3 - 1.5f) * 200f, (1.5f - (float)num4) * 200f, 0f),
					localRotRoad = GetRoadRotateEulerAngle(num2)
				});
			}
		}
		m_scrollListBlock.Count = m_blockItems.Count;
	}

	private void RefreshBossRoom(TDDungeonRandom randomDungeonTpl)
	{
		int bossRoomDir = randomDungeonTpl.bossRoomDir;
		if (bossRoomDir > 0 && !string.IsNullOrEmpty(randomDungeonTpl.bossRoomPrefab))
		{
			int roadEnd = GetRoadEnd(randomDungeonTpl);
			if (roadEnd >= 0)
			{
				int num = roadEnd % 4;
				int num2 = roadEnd / 4;
				Vector3 bossRoomPosDif = GetBossRoomPosDif(bossRoomDir);
				m_imgBossRoom.Value = "UI/Texture/MiniMap/RandomDungeon/tex_" + randomDungeonTpl.bossRoomPrefab + ".png";
				m_localPosBossRoom.Value = new Vector3(((float)num - 1.5f) * 200f + bossRoomPosDif.x, (1.5f - (float)num2) * 200f + bossRoomPosDif.y, 0f);
				m_localRotBossRoom.Value = GetBossRoomRotateEulerAngle(bossRoomDir);
			}
		}
	}

	private static List<int> GetPathGroup(TDDungeonRandom randomDungeonTpl)
	{
		if (randomDungeonTpl.pathGroup == null || randomDungeonTpl.pathGroup.Count <= 1 || randomDungeonTpl.pathGroup.get_Item(1) == null)
		{
			return new List<int>();
		}
		return randomDungeonTpl.pathGroup.get_Item(1);
	}

	private static int GetRoadEnd(TDDungeonRandom randomDungeonTpl)
	{
		if (randomDungeonTpl.pathGroup == null || randomDungeonTpl.pathGroup.Count <= 0 || randomDungeonTpl.pathGroup.get_Item(0) == null || randomDungeonTpl.pathGroup.get_Item(0).Count <= 1)
		{
			return -1;
		}
		return randomDungeonTpl.pathGroup.get_Item(0).get_Item(1);
	}

	private static Vector3 GetRoadRotateEulerAngle(int road)
	{
		switch (road)
		{
		case 2:
		case 6:
		case 10:
		case 14:
			return new Vector3(0f, 0f, 90f);
		case 4:
		case 12:
		case 13:
			return new Vector3(0f, 0f, 180f);
		case 8:
		case 9:
		case 11:
			return new Vector3(0f, 0f, -90f);
		default:
			return Vector3.zero;
		}
	}

	private static Vector3 GetBossRoomPosDif(int bossRoomDir)
	{
		float num = 300f;
		return bossRoomDir switch
		{
			1 => new Vector3(0f - num, 0f, 0f), 
			2 => new Vector3(0f, 0f - num, 0f), 
			4 => new Vector3(num, 0f, 0f), 
			8 => new Vector3(0f, num, 0f), 
			_ => Vector3.zero, 
		};
	}

	private static Vector3 GetBossRoomRotateEulerAngle(int bossRoomDir)
	{
		return bossRoomDir switch
		{
			1 => new Vector3(0f, 0f, 180f), 
			2 => new Vector3(0f, 0f, -90f), 
			4 => Vector3.zero, 
			8 => new Vector3(0f, 0f, 90f), 
			_ => Vector3.zero, 
		};
	}

	private void OnAddBlock(GameObject go, int index, bool isReload, CellDungeonMapBlock cell)
	{
		if (cell != null && index >= 0 && index < m_blockItems.Count)
		{
			cell.SetDataContent(m_blockItems.get_Item(index), index);
		}
	}
}
