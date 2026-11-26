using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ObjectPreload
{
	private Dictionary<long, ModelStoreData> m_modelStoreDic = new Dictionary<long, ModelStoreData>();

	private Dictionary<long, EffectStoreData> m_effectStoreDic = new Dictionary<long, EffectStoreData>();

	private Dictionary<long, TimelineStoreData> m_timelineStoreDic = new Dictionary<long, TimelineStoreData>();

	private Dictionary<long, TextureStoreData> m_textureStoreDic = new Dictionary<long, TextureStoreData>();

	private bool m_modelStored;

	private bool m_effectStored;

	private bool m_timelineStored;

	private bool m_textureStored;

	private readonly string TimeLineFolder = "Timeline/Battle/{0}.prefab";

	public int battlePreloadId = 1;

	private int m_damageElementHitPreloadCount;

	private int m_enemySoldierCnt = 1;

	private int m_playerSoldierCnt = 1;

	public ObjectPreload(int entityId)
	{
		battlePreloadId = entityId;
		m_modelStored = false;
		m_effectStored = false;
		m_timelineStored = false;
		m_textureStored = false;
	}

	public ObjectPreload StartPreload()
	{
		PreloadEffect(BattleConfigManager.Data.breakCameraEffect);
		PreloadEffect(BattleConfigManager.Data.breakEliteCameraEffect);
		PreloadEffect(BattleConfigManager.Data.breakEliteMonsterEffect);
		PreloadEffect(BattleConfigManager.Data.sceneDarken);
		return this;
	}

	public void Dispose()
	{
		m_modelStoreDic.Clear();
		m_effectStoreDic.Clear();
		m_timelineStoreDic.Clear();
		m_textureStoreDic.Clear();
		UnpreloadComponent.UnmarkReference(battlePreloadId);
	}

	public void BackgroundPreload()
	{
	}

	public void BackgroundUnload()
	{
	}

	public void Build(Action onStoreOver)
	{
		m_modelStored = false;
		m_effectStored = false;
		m_timelineStored = false;
		m_textureStored = false;
		ModelManager.Store(m_modelStoreDic, () =>
		{
			m_modelStored = true;
			CheckPreloadFinish(onStoreOver);
		});
		EffectManager.Store(m_effectStoreDic);
		m_effectStored = true;
		TimelineManager.Store(m_timelineStoreDic, () =>
		{
			m_timelineStored = true;
			CheckPreloadFinish(onStoreOver);
		});
		TextureManager.Store(m_textureStoreDic, () =>
		{
			m_textureStored = true;
			CheckPreloadFinish(onStoreOver);
		});
		UnpreloadComponent.MarkAllReference();
	}

	private void CheckPreloadFinish(Action onStoreOver)
	{
		if (m_textureStored && m_modelStored && m_effectStored && m_timelineStored)
		{
			onStoreOver?.Invoke();
		}
	}

	protected void PreloadEffect(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			int hashCode = path.GetHashCode();
			if (m_effectStoreDic.ContainsKey(hashCode))
			{
				EffectStoreData value = m_effectStoreDic.get_Item((long)hashCode);
				value.count++;
				m_effectStoreDic.set_Item((long)hashCode, value);
			}
			else
			{
				m_effectStoreDic.Add(hashCode, new EffectStoreData
				{
					index = hashCode,
					path = path,
					count = 1,
					streamLoadPriority = EStreamLoadPriority.PriorityLow
				});
			}
			UnpreloadComponent.AddEffectMark(hashCode, battlePreloadId);
		}
	}

	public void ExtendLoadTimeline(List<string> paths, Action onStoreOver)
	{
		if (paths == null || paths.Count == 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		foreach (string path in paths)
		{
			PreloadTimeline(string.Format(TimeLineFolder, path), m_timelineStoreDic);
		}
		TimelineManager.Store(m_timelineStoreDic, onStoreOver);
		UnpreloadComponent.MarkAllReference();
	}

	private void PreloadTimeline(string path, Dictionary<long, TimelineStoreData> timeStoreDic, EStreamLoadPriority priority = EStreamLoadPriority.PriorityLow)
	{
		int hashCode = path.GetHashCode();
		if (timeStoreDic.ContainsKey(hashCode))
		{
			TimelineStoreData value = timeStoreDic.get_Item((long)hashCode);
			value.count++;
			timeStoreDic.set_Item((long)hashCode, value);
		}
		else
		{
			timeStoreDic.Add(hashCode, new TimelineStoreData
			{
				index = hashCode,
				count = 1,
				path = path,
				priority = priority
			});
		}
		UnpreloadComponent.AddTimelineMark(hashCode, battlePreloadId);
	}

	protected void PreloadTexture(ResourceMap data)
	{
		if (data == null || data.textures == null)
		{
			return;
		}
		for (int i = 0; i < data.textures.Count; i++)
		{
			string text = data.textures.get_Item(i);
			int hashCode = text.GetHashCode();
			if (!m_textureStoreDic.ContainsKey(hashCode))
			{
				m_textureStoreDic.Add(hashCode, new TextureStoreData
				{
					index = hashCode,
					path = text
				});
			}
			UnpreloadComponent.AddTextureMark(hashCode, battlePreloadId);
		}
	}

	protected void PreloadModel(string path, int count = 1)
	{
		int hashCode = path.GetHashCode();
		if (m_modelStoreDic.ContainsKey(hashCode))
		{
			if (path == null)
			{
				m_modelStoreDic.Remove(hashCode);
				return;
			}
			ModelStoreData value = m_modelStoreDic.get_Item((long)hashCode);
			value.count += count;
			m_modelStoreDic.set_Item((long)hashCode, value);
			UnpreloadComponent.AddModelMark(hashCode, battlePreloadId);
		}
		else if (string.IsNullOrEmpty(path))
		{
			Debug.LogError("ID :" + hashCode + "  的路径为\ufffd?");
		}
		else
		{
			m_modelStoreDic.Add(hashCode, new ModelStoreData
			{
				index = hashCode,
				count = count,
				path = path
			});
			UnpreloadComponent.AddModelMark(hashCode, battlePreloadId);
		}
	}
}
