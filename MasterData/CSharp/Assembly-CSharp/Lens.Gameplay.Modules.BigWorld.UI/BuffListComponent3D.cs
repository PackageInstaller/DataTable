using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BuffListComponent3D : CommonBarComponent3D
{
	public Canvas canvas;

	public int maxShowBuffCount = 5;

	public Transform buffNode;

	public LTextMeshProUGUI buffCount;

	public Animation addAnimation;

	public string addAnimationName = "anim_battle_3dHp_buff_addnum";

	public Vector3 offset;

	public RectTransform TMPRoot;

	public float buffStartPos = 20f;

	public float buffSpacing = 40f;

	public float tmpStartPos = 20f;

	public float tmpSpacing = 40f;

	private List<BuffComponent> m_currentBuffcoms = new List<BuffComponent>();

	private List<BaseElement> m_removeEles = new List<BaseElement>();

	private List<BaseElement> m_allBuffEles = new List<BaseElement>();

	private List<BuffComponent> m_removeBuffs = new List<BuffComponent>();

	private List<BuffComponent> m_coreBuff = new List<BuffComponent>();

	private List<BuffComponent> m_otherBuff = new List<BuffComponent>();

	private readonly Dictionary<BaseElement, ulong> m_eleUidSnapshot = new Dictionary<BaseElement, ulong>();

	private AliveData m_data;

	private int m_monitorId = -1;

	private Vector3 m_tmpRootInitLocalPos;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		AliveEntity aliveEntity = m_aliveEntity.entity as AliveEntity;
		m_data = aliveEntity.data;
		if (m_data == null)
		{
			return;
		}
		m_monitorId = ElementMonitorManager.RegisterCheck(m_data.entityId, OnElementCheck, OnElementMonitored, (ElementSnapshot _) =>
		{
			RefreshBuff();
		});
		if (m_data.elementProperty.existElements != null)
		{
			foreach (BaseElement existElement in m_data.elementProperty.existElements)
			{
				OnAddElement(existElement);
			}
		}
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Add(OnEntityChange);
		buffCount.text = string.Empty;
		if (TMPRoot != null)
		{
			m_tmpRootInitLocalPos = TMPRoot.localPosition;
		}
		if (IsBoss())
		{
			gameObject.transform.localPosition = Vector3.zero;
			if (TMPRoot != null)
			{
				TMPRoot.localPosition = m_tmpRootInitLocalPos;
			}
			return;
		}
		gameObject.transform.localPosition = offset;
		if (TMPRoot != null)
		{
			Vector3 localPosition = TMPRoot.localPosition;
			TMPRoot.localPosition = new Vector3(localPosition.x + offset.x, localPosition.y + offset.y * 2f, localPosition.z + offset.z);
		}
	}

	protected new bool IsBoss()
	{
		if ((m_aliveEntity.entity as AliveEntity).data is MonsterData monsterData)
		{
			if (monsterData.monsterType != EMonsterType.BOSS)
			{
				return monsterData.monsterType == EMonsterType.Elite;
			}
			return true;
		}
		return false;
	}

	public override void Release()
	{
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Remove(OnEntityChange);
		if (m_data != null && m_monitorId >= 0)
		{
			ElementMonitorManager.UnRegisterCheck(m_data.entityId, m_monitorId);
			m_monitorId = -1;
		}
		ClearBuff();
		if (TMPRoot != null)
		{
			TMPRoot.localPosition = m_tmpRootInitLocalPos;
		}
	}

	public override void MonoUpdate()
	{
		RefreshBuff();
	}

	public void OnEntityChange(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		if (!(EntityManager.ControllingHeroEntity.entity is HeroEntity heroEntity) || !heroEntity.IsValid())
		{
			return;
		}
		for (int i = 0; i < m_allBuffEles.Count; i++)
		{
			BaseElement baseElement = m_allBuffEles.get_Item(i);
			if (!(baseElement.config == null) && !(heroEntity.data.heroConfig == null) && !Contains(baseElement) && heroEntity.data.heroConfig.GetMainElementld().Contains(baseElement.elementConfigId))
			{
				AddElement(baseElement);
			}
		}
		RebuildBuffLayout();
	}

	private bool OnElementCheck(ElementSnapshot snapshot)
	{
		if (snapshot.elementId <= 0)
		{
			return false;
		}
		return TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(snapshot.elementId) != null;
	}

	private void OnElementMonitored(ElementSnapshot snapshot)
	{
		BaseElement baseElement = m_data?.elementProperty.GetExistByUniqueId(snapshot.uniqueId);
		if (baseElement != null)
		{
			OnAddElement(baseElement);
		}
	}

	private void OnAddElement(BaseElement ele)
	{
		if (ele == null || ele.free || ele.config == null)
		{
			return;
		}
		if (ele.elementType == EElementType.StackElement)
		{
			if (!Contains(ele))
			{
				AddElement(ele);
			}
			else
			{
				RefreshBuff();
			}
		}
		else
		{
			if (TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(ele.elementConfigId) == null)
			{
				return;
			}
			BuffComponent buffComponent = null;
			foreach (BuffComponent currentBuffcom in m_currentBuffcoms)
			{
				if (currentBuffcom is BuffElementComponent buffElementComponent && buffElementComponent.elementConfigId == ele.elementConfigId)
				{
					buffComponent = currentBuffcom;
					break;
				}
			}
			if (buffComponent != null)
			{
				buffComponent.RefreshElement(ele);
				m_eleUidSnapshot.set_Item(ele, ele.uniqueId);
			}
			else
			{
				AddElement(ele);
			}
		}
	}

	private void RefreshBuff()
	{
		if (m_data == null || EntityManager.ControllingEntity == null)
		{
			return;
		}
		m_removeBuffs.Clear();
		foreach (BuffComponent currentBuffcom in m_currentBuffcoms)
		{
			if (!IsSelfAliveElement(currentBuffcom.element))
			{
				m_removeBuffs.Add(currentBuffcom);
			}
		}
		m_removeEles.Clear();
		for (int i = 0; i < m_allBuffEles.Count; i++)
		{
			if (!IsSelfAliveElement(m_allBuffEles.get_Item(i)))
			{
				m_removeEles.Add(m_allBuffEles.get_Item(i));
			}
		}
		for (int j = 0; j < m_removeEles.Count; j++)
		{
			m_allBuffEles.Remove(m_removeEles.get_Item(j));
			m_eleUidSnapshot.Remove(m_removeEles.get_Item(j));
			RefreshCount();
		}
		if (m_removeBuffs.Count > 0)
		{
			for (int k = 0; k < m_removeBuffs.Count; k++)
			{
				BuffComponent buffComponent = m_removeBuffs.get_Item(k);
				if (Contains(buffComponent.element))
				{
					BuffComponent buff = m_removeBuffs.get_Item(k);
					m_currentBuffcoms.Remove(buffComponent);
					ReturnToPool(buff);
					m_allBuffEles.Remove(buffComponent.element);
					m_eleUidSnapshot.Remove(buffComponent.element);
				}
			}
			if (m_currentBuffcoms.Count < maxShowBuffCount && m_allBuffEles.Count > maxShowBuffCount)
			{
				for (int l = 0; l < m_allBuffEles.Count; l++)
				{
					if (!Contains(m_allBuffEles.get_Item(l)) && m_currentBuffcoms.Count < maxShowBuffCount)
					{
						OnAddElement(m_allBuffEles.get_Item(l));
					}
				}
			}
			RefreshCount();
			RebuildBuffLayout();
		}
		if (m_currentBuffcoms.Count < maxShowBuffCount && m_allBuffEles.Count > 0)
		{
			for (int m = 0; m < m_allBuffEles.Count; m++)
			{
				if (!Contains(m_allBuffEles.get_Item(m)) && m_currentBuffcoms.Count < maxShowBuffCount)
				{
					OnAddElement(m_allBuffEles.get_Item(m));
				}
			}
		}
		foreach (BuffComponent currentBuffcom2 in m_currentBuffcoms)
		{
			currentBuffcom2.Refresh();
		}
	}

	private void RefreshCount()
	{
		if (buffCount == null)
		{
			return;
		}
		bool flag = m_allBuffEles.Count > m_currentBuffcoms.Count;
		if (buffCount.gameObject.activeSelf != flag)
		{
			buffCount.gameObject.SetActive(flag);
		}
		if (m_allBuffEles.Count > m_currentBuffcoms.Count)
		{
			int num = m_allBuffEles.Count - m_currentBuffcoms.Count;
			string text = $"+{num}";
			string text2 = buffCount.text;
			if (string.IsNullOrEmpty(text2) || !text2.Equals(text))
			{
				buffCount.gameObject.SetActive(value: false);
				buffCount.gameObject.SetActive(value: true);
				addAnimation?.Play(addAnimationName, PlayMode.StopAll);
			}
			buffCount.text = text;
		}
	}

	private bool Contains(BaseElement ele)
	{
		foreach (BuffComponent currentBuffcom in m_currentBuffcoms)
		{
			if (currentBuffcom.element != null && currentBuffcom.element == ele)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsSelfAliveElement(BaseElement ele)
	{
		if (ele != null && !ele.free && m_eleUidSnapshot.TryGetValue(ele, out var value))
		{
			return ele.uniqueId == value;
		}
		return false;
	}

	private bool CheckMaxCount(BaseElement ele)
	{
		if (!(EntityManager.ControllingHeroEntity.entity is HeroEntity heroEntity) || !heroEntity.IsValid())
		{
			return true;
		}
		if (m_currentBuffcoms.Count >= maxShowBuffCount)
		{
			if (!heroEntity.data.heroConfig.GetMainElementld().Contains(ele.elementConfigId))
			{
				RefreshCount();
				return true;
			}
			for (int i = 0; i < m_currentBuffcoms.Count; i++)
			{
				BuffComponent buffComponent = m_currentBuffcoms.get_Item(i);
				if (!heroEntity.data.heroConfig.GetMainElementld().Contains(buffComponent.elementConfigId) && !Contains(ele))
				{
					buffComponent.transform.SetParent(null);
					buffComponent.transform.position = Vector3.zero;
					m_currentBuffcoms.RemoveAt(i);
					ReturnToPool(buffComponent);
					break;
				}
			}
			if (m_currentBuffcoms.Count >= maxShowBuffCount)
			{
				RefreshCount();
				return true;
			}
		}
		return false;
	}

	private void AddElement(BaseElement ele)
	{
		if (m_data == null || !(EntityManager.ControllingHeroEntity.entity is HeroEntity heroEntity) || !heroEntity.IsValid())
		{
			return;
		}
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(ele.elementConfigId);
		if (data == null || data.unitId.Length == 0 || EntityManager.ControllingEntity == null || ele.config == null)
		{
			return;
		}
		if (!m_allBuffEles.Contains(ele))
		{
			m_allBuffEles.Add(ele);
		}
		m_eleUidSnapshot.set_Item(ele, ele.uniqueId);
		if (CheckMaxCount(ele))
		{
			return;
		}
		if (!Contains(ele))
		{
			EElementType elementType = ele.elementType;
			GetBuffComponentFromPool(elementType, (BuffComponent buff) =>
			{
				if (!(buff == null))
				{
					if (ele.config == null || ele.free || CheckMaxCount(ele))
					{
						ReturnToPool(buff);
					}
					else
					{
						if (elementType == EElementType.StackElement)
						{
							buff.transform.localScale = Vector3.one * 0.9f;
						}
						else
						{
							buff.transform.localScale = Vector3.one;
						}
						buff.SetElement(ele);
						buff.Refresh();
						buff.transform.localRotation = Quaternion.identity;
						m_currentBuffcoms.Add(buff);
						RebuildBuffLayout();
						RefreshCount();
					}
				}
			});
		}
		else
		{
			RefreshCount();
		}
	}

	public void GetBuffComponentFromPool(EElementType type, Action<BuffComponent> onGet)
	{
		FloatingBarManager.EPrefabType prefabType = FloatingBarManager.EPrefabType.BUFF_INFO;
		if (type == EElementType.StackElement)
		{
			prefabType = FloatingBarManager.EPrefabType.STACK_INFO;
		}
		if (type == EElementType.TriggerElement)
		{
			prefabType = FloatingBarManager.EPrefabType.ENTRY_INFO;
		}
		FloatingBarManager.GetBuffCom(prefabType, (BuffComponent buff) =>
		{
			if (buff == null)
			{
				onGet?.Invoke(null);
			}
			else
			{
				buff.DoReset();
				buff.transform.SetParent(buffNode, worldPositionStays: false);
				buff.transform.localPosition = Vector3.zero;
				if (prefabType == FloatingBarManager.EPrefabType.BUFF_INFO)
				{
					BuffElementComponent buffElement = buff as BuffElementComponent;
					if ((object)buffElement != null)
					{
						FloatingBarManager.GetBuffCom(FloatingBarManager.EPrefabType.BUFF_INFO_TMP, (BuffComponent tmpBuff) =>
						{
							if (tmpBuff is BuffElementTMPComponent buffElementTMPComponent)
							{
								buffElementTMPComponent.DoReset();
								Transform parent = ((TMPRoot != null) ? TMPRoot : buffNode);
								buffElementTMPComponent.transform.SetParent(parent, worldPositionStays: false);
								buffElementTMPComponent.transform.localPosition = Vector3.zero;
								buffElementTMPComponent.transform.localRotation = Quaternion.identity;
								buffElementTMPComponent.transform.localScale = Vector3.one;
								buffElement.SetPairedTmp(buffElementTMPComponent);
							}
							onGet?.Invoke(buff);
						});
						return;
					}
				}
				onGet?.Invoke(buff);
			}
		});
	}

	private void RebuildBuffLayout()
	{
		if (!(EntityManager.ControllingHeroEntity.entity is AliveEntity aliveEntity) || !aliveEntity.IsValid() || !(aliveEntity.data is HeroData heroData))
		{
			return;
		}
		m_coreBuff.Clear();
		m_otherBuff.Clear();
		m_currentBuffcoms.Sort(OnSortBuff);
		for (int i = 0; i < m_currentBuffcoms.Count; i++)
		{
			BuffComponent buffComponent = m_currentBuffcoms.get_Item(i);
			if (heroData.heroConfig.GetMainElementld().Contains(buffComponent.elementConfigId))
			{
				m_coreBuff.Add(buffComponent);
			}
			else
			{
				m_otherBuff.Add(buffComponent);
			}
		}
		m_currentBuffcoms.Clear();
		for (int j = 0; j < m_coreBuff.Count; j++)
		{
			m_currentBuffcoms.Add(m_coreBuff.get_Item(j));
		}
		for (int k = 0; k < m_otherBuff.Count; k++)
		{
			m_currentBuffcoms.Add(m_otherBuff.get_Item(k));
		}
		for (int l = 0; l < m_currentBuffcoms.Count; l++)
		{
			BuffComponent buffComponent2 = m_currentBuffcoms.get_Item(l);
			buffComponent2.transform.SetSiblingIndex(l);
			buffComponent2.ApplyLayoutPosition(new Vector2(buffStartPos + buffSpacing * (float)l - offset.x, 0f - offset.y));
			if (buffComponent2 is BuffElementComponent buffElementComponent && buffElementComponent.pairedTmp != null)
			{
				buffElementComponent.pairedTmp.transform.SetSiblingIndex(l);
				buffElementComponent.pairedTmp.ApplyLayoutPosition(new Vector2(tmpStartPos + tmpSpacing * (float)l - offset.x, 0f - offset.y));
				AlignTmpToBuffRow(buffElementComponent.pairedTmp.transform as RectTransform, buffComponent2.transform as RectTransform);
			}
		}
	}

	private static void AlignTmpToBuffRow(RectTransform tmpRect, RectTransform buffRect)
	{
		if (!(tmpRect == null) && !(buffRect == null))
		{
			Transform parent = tmpRect.parent;
			if (!(parent == null))
			{
				Vector3 position = buffRect.TransformPoint(buffRect.rect.center);
				float y = parent.InverseTransformPoint(position).y;
				Vector3 localPosition = tmpRect.localPosition;
				localPosition.y = y + (tmpRect.pivot.y - 0.5f) * tmpRect.rect.height;
				tmpRect.localPosition = localPosition;
			}
		}
	}

	private int OnSortBuff(BuffComponent x, BuffComponent y)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(x.elementConfigId);
		TDBuffInfo data2 = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(y.elementConfigId);
		if (data.displaypriority != data2.displaypriority)
		{
			if (data.displaypriority >= data2.displaypriority)
			{
				return -1;
			}
			return 1;
		}
		if (!(x.addTime < y.addTime))
		{
			return 1;
		}
		return -1;
	}

	private void ReturnToPool(BuffComponent buff)
	{
		buff.DoReset();
		if (buff is StackElementComponent)
		{
			FloatingBarManager.RecycleBattleHead(buff, FloatingBarManager.EPrefabType.STACK_INFO);
			return;
		}
		RecyclePairedTmp(buff);
		FloatingBarManager.RecycleBattleHead(buff, FloatingBarManager.EPrefabType.BUFF_INFO);
	}

	private void RecyclePairedTmp(BuffComponent buff)
	{
		if (buff is BuffElementComponent buffElementComponent && buffElementComponent.pairedTmp != null)
		{
			BuffElementTMPComponent pairedTmp = buffElementComponent.pairedTmp;
			buffElementComponent.SetPairedTmp(null);
			pairedTmp.DoReset();
			FloatingBarManager.RecycleBattleHead(pairedTmp, FloatingBarManager.EPrefabType.BUFF_INFO_TMP);
		}
	}

	public void ClearBuff()
	{
		foreach (BuffComponent currentBuffcom in m_currentBuffcoms)
		{
			if (currentBuffcom is StackElementComponent)
			{
				FloatingBarManager.RecycleBattleHead(currentBuffcom, FloatingBarManager.EPrefabType.STACK_INFO);
				continue;
			}
			RecyclePairedTmp(currentBuffcom);
			FloatingBarManager.RecycleBattleHead(currentBuffcom, FloatingBarManager.EPrefabType.BUFF_INFO);
		}
		m_coreBuff.Clear();
		m_otherBuff.Clear();
		m_removeBuffs.Clear();
		m_removeEles.Clear();
		m_currentBuffcoms.Clear();
		m_allBuffEles.Clear();
		m_eleUidSnapshot.Clear();
		buffCount.text = string.Empty;
	}
}
