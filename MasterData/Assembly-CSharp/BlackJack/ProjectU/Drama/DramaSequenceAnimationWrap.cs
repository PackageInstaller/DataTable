using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaSequenceAnimationWrap : MonoBehaviour
{
	[Serializable]
	public class DramaPramaInfo
	{
		public int m_id;

		public string m_tag;

		public DramaExcuteType m_runtimeType;

		public float m_startFrame;

		public List<DramaParam> m_dramaParams;
	}

	[Serializable]
	public enum DramaExcuteType : byte
	{
		Parallel,
		Serial
	}

	[Serializable]
	public class DramaParam
	{
		[Serializable]
		public class SerializeDictionary : SerializableDictionary<string, SerializeType>
		{
		}

		public DramaBase.E_DramaType m_dramaType;

		public string m_tag;

		public SerializeDictionary m_dramaParamsDict;

		public void GetCtx(ref Dictionary<string, object> p1)
		{
			foreach (KeyValuePair<string, SerializeType> item in m_dramaParamsDict)
			{
				switch (item.Value.m_type)
				{
				case "INT":
					p1.Add(item.Key, item.Value.m_intValue);
					break;
				case "LONG":
					p1.Add(item.Key, item.Value.m_longValue);
					break;
				case "FLOAT":
					p1.Add(item.Key, item.Value.m_floatValue);
					break;
				case "DOUBLE":
					p1.Add(item.Key, item.Value.m_doubleValue);
					break;
				case "BOOL":
					p1.Add(item.Key, item.Value.m_boolValue);
					break;
				case "STRING":
					p1.Add(item.Key, item.Value.m_stringValue);
					break;
				case "VECTOR3":
					p1.Add(item.Key, item.Value.m_vector3Value);
					break;
				case "COLOR":
					p1.Add(item.Key, item.Value.m_colorValue);
					break;
				case "GAMEOBJECT":
					p1.Add(item.Key, item.Value.m_objectReference);
					break;
				case "ENUM":
					p1.Add(item.Key, item.Value.m_enumValueIndex);
					break;
				}
			}
		}

		public void GetCtx(DramaBase p1)
		{
			if (p1 == null)
			{
				return;
			}
			foreach (KeyValuePair<string, SerializeType> item in m_dramaParamsDict)
			{
				switch (item.Value.m_type)
				{
				case "INT":
					p1.Set(item.Key, item.Value.m_intValue);
					break;
				case "LONG":
					p1.Set(item.Key, item.Value.m_longValue);
					break;
				case "FLOAT":
					p1.Set(item.Key, item.Value.m_floatValue);
					break;
				case "DOUBLE":
					p1.Set(item.Key, item.Value.m_doubleValue);
					break;
				case "BOOL":
					p1.Set(item.Key, item.Value.m_boolValue);
					break;
				case "STRING":
					p1.Set(item.Key, item.Value.m_stringValue);
					break;
				case "VECTOR3":
					p1.Set(item.Key, item.Value.m_vector3Value);
					break;
				case "COLOR":
					p1.Set(item.Key, item.Value.m_colorValue);
					break;
				case "GAMEOBJECT":
					p1.Set(item.Key, item.Value.m_objectReference);
					break;
				case "ENUM":
					p1.Set(item.Key, item.Value.m_enumValueIndex);
					break;
				}
			}
		}
	}

	[Serializable]
	public class SerializeType
	{
		public int m_intValue;

		public long m_longValue;

		public float m_floatValue;

		public double m_doubleValue;

		public bool m_boolValue;

		public string m_stringValue;

		public int m_enumValueIndex;

		public Color m_colorValue;

		public Vector3 m_vector3Value;

		public GameObject m_objectReference;

		public string m_type;
	}

	[Serializable]
	public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		[SerializeField]
		public List<TKey> m_keys;

		[SerializeField]
		public List<TValue> m_values;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			Clear();
			int num = Mathf.Min(m_keys.Count, m_values.Count);
			for (int i = 0; i < num; i++)
			{
				base.set_Item(m_keys.get_Item(i), m_values.get_Item(i));
			}
		}
	}

	[SerializeField]
	protected List<DramaPramaInfo> m_dramaPramaInfos;

	public GameObject ActorRoot { get; set; }

	public DramaTimeline Register(GameObject p1 = null)
	{
		DramaTimeline dramaTimeline = MonoSingleton<DramaManager>.Instance.CreateDramaTimeline();
		ActorRoot = p1;
		CreateDramaListFromParamInfo(dramaTimeline);
		return dramaTimeline;
	}

	public DramaTimeline Register(SceneActorBase p1)
	{
		DramaTimelineActor dramaTimelineActor = MonoSingleton<DramaManager>.Instance.CreateDramaTimelineActor();
		dramaTimelineActor.sceneActor = p1;
		ActorRoot = ((p1 != null) ? p1.gameObject : null);
		CreateDramaListFromParamInfo(dramaTimelineActor);
		return dramaTimelineActor;
	}

	public void CreateDramaListFromParamInfo(DramaTimeline p1)
	{
		foreach (DramaPramaInfo dramaPramaInfo in m_dramaPramaInfos)
		{
			DramaSequence dramaSequence = new DramaSequence();
			float num = dramaPramaInfo.m_startFrame / 30f;
			if ((double)num > 1E-05)
			{
				DramaBase dramaBase = dramaSequence.CreateDrama(DramaBase.E_DramaType.E_TimeDelay);
				dramaBase.Tag = "empty";
				dramaBase.Set("duration", num);
				dramaBase.ParseData();
			}
			DramaBase dramaBase2 = ParseDramaParamInfo(dramaSequence, dramaPramaInfo, num);
			dramaBase2.miStartFrame = num;
			dramaSequence.AppendDrama(dramaBase2);
			p1.AddDramaSequence(dramaSequence);
		}
	}

	public List<DramaParam> GetDramaParamInfos(DramaBase.E_DramaType p1)
	{
		List<DramaParam> list = new List<DramaParam>();
		foreach (DramaPramaInfo dramaPramaInfo in m_dramaPramaInfos)
		{
			foreach (DramaParam dramaParam in dramaPramaInfo.m_dramaParams)
			{
				if (dramaParam.m_dramaType == p1)
				{
					list.Add(dramaParam);
				}
			}
		}
		return list;
	}

	protected DramaBase ParseDramaParamInfo(DramaSequence p1, DramaPramaInfo p2, float p3 = 0f)
	{
		List<DramaBase> list = new List<DramaBase>();
		if (p2.m_runtimeType == DramaExcuteType.Parallel)
		{
			DramaParallel dramaParallel = (DramaParallel)DramaBase.CreateDrama(DramaBase.E_DramaType.E_DramaParallel);
			foreach (DramaParam dramaParam in p2.m_dramaParams)
			{
				DramaBase dramaBase = p1.CreateDramaFromParamContext(dramaParam, ActorRoot);
				if (dramaBase != null)
				{
					dramaBase.miStartFrame = p3;
					if (dramaParam.m_dramaType == DramaBase.E_DramaType.E_DramaParallel)
					{
						DramaPramaInfo p4 = FindDramaParamInfo(((DramaParallel)dramaBase).DramaParamListId);
						dramaBase = ParseDramaParamInfo(p1, p4, p3);
						dramaBase.ParseData();
					}
					list.Add(dramaBase);
				}
			}
			dramaParallel.AddDramas(list);
			return dramaParallel;
		}
		DramaChain dramaChain = (DramaChain)DramaBase.CreateDrama(DramaBase.E_DramaType.E_DramaChain);
		foreach (DramaParam dramaParam2 in p2.m_dramaParams)
		{
			DramaBase dramaBase2 = p1.CreateDramaFromParamContext(dramaParam2, ActorRoot);
			if (dramaBase2 != null)
			{
				if (dramaParam2.m_dramaType == DramaBase.E_DramaType.E_DramaParallel)
				{
					DramaPramaInfo p5 = FindDramaParamInfo(((DramaParallel)dramaBase2).DramaParamListId);
					dramaBase2 = ParseDramaParamInfo(p1, p5);
					dramaBase2.ParseData();
				}
				list.Add(dramaBase2);
			}
		}
		dramaChain.AddDramas(list);
		return dramaChain;
	}

	protected DramaPramaInfo FindDramaParamInfo(int p1)
	{
		foreach (DramaPramaInfo dramaPramaInfo in m_dramaPramaInfos)
		{
			if (dramaPramaInfo.m_id == p1)
			{
				return dramaPramaInfo;
			}
		}
		return null;
	}

	public List<DramaPramaInfo> GetDramaPramaInfoList()
	{
		return m_dramaPramaInfos;
	}
}
