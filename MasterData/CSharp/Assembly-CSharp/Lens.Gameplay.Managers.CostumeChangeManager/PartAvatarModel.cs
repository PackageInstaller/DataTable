using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class PartAvatarModel : AvatarModelBase
{
	private HashSet<PartAsset.PartType> m_partSet = new HashSet<PartAsset.PartType>();

	private bool m_isAllPartLoaded;

	public override string modelName => "PartAvatarModel";

	public override EBiologyOrder order => EBiologyOrder.Part;

	public PartSerializeData partData => sData.part;

	public override void OnInitialize()
	{
		UpdateAllPart();
	}

	public override void OnEnable()
	{
		ResetRendererBlendShape();
	}

	public override void OnDestroy()
	{
		DisposeAllPart();
	}

	public override void OnMessage(EAvatarEvent eve, AvatarMessage message = null)
	{
		switch (eve)
		{
		case EAvatarEvent.LodUpdated:
			UpdateAllPart();
			break;
		case EAvatarEvent.MaterialMapUpdated:
		{
			MaterialMapUpdatedMessage message2 = message as MaterialMapUpdatedMessage;
			OnUpdateMaterial(message2);
			break;
		}
		}
	}

	public bool GetEnable()
	{
		return avatar.modelControl.renderBev.GetEnable();
	}

	public void AddPart(string partName)
	{
		UpdatePart(partName);
	}

	public void UpdatePart(string partName)
	{
		if (!partData.avatarPartMap.TryGetValue(partName, out var value))
		{
			if (BiologyUtility.IsConnected(target))
			{
				return;
			}
			value = new AvatarPart(registry.avatar, partName);
			partData.avatarPartMap.Add(value);
		}
		value.onPartPreUpdated = OnPartPreUpdated;
		value.onPartUpdated = OnPartUpdated;
		if (!value.UpdateLod(sData.lod.theoryLodLv, Macro.isForceSyncLoadAsset || sData.isSync) && CompletePartUpdate(value))
		{
			partData.updateAllPartAction?.Invoke();
		}
	}

	private void OnPartPreUpdated(AvatarPart part)
	{
		SendPartMessage(part, EAvatarEvent.PartPreUpdated);
	}

	private void OnPartUpdated(AvatarPart part)
	{
		bool flag = CompletePartUpdate(part);
		SendPartMessage(part, EAvatarEvent.PartUpdated);
		partData.updatePartAction?.Invoke(part.partType, part.practicalLodLv);
		if (flag)
		{
			partData.updateAllPartAction?.Invoke();
		}
	}

	private bool CompletePartUpdate(AvatarPart part)
	{
		bool flag = false;
		if (m_partSet.Count > 0)
		{
			m_partSet.Remove(part.partType);
			flag = m_partSet.Count == 0;
			if (flag)
			{
				m_isAllPartLoaded = true;
				foreach (AvatarPart value in partData.avatarPartMap.Values)
				{
					value.ApplyEnable(m_isAllPartLoaded, ERenderLayer.PartAvatarModel);
				}
			}
			else
			{
				part.ApplyEnable(m_isAllPartLoaded, ERenderLayer.PartAvatarModel);
			}
		}
		else
		{
			part.ApplyEnable(enable: true, ERenderLayer.PartAvatarModel);
		}
		return flag;
	}

	private void SendPartMessage(AvatarPart part, EAvatarEvent eve)
	{
		PartUpdatedMessage partUpdatedMessage = ClassManager.Get<PartUpdatedMessage>();
		partUpdatedMessage.part = part;
		SendMessage(eve, partUpdatedMessage);
		ClassManager.Free(partUpdatedMessage);
	}

	public void UpdateAllPart()
	{
		if (m_partSet.Count == 0)
		{
			foreach (AvatarPart value in partData.avatarPartMap.Values)
			{
				m_partSet.Add(value.partType);
			}
		}
		foreach (string key in partData.avatarPartMap.Keys)
		{
			UpdatePart(key);
		}
		SendMessage(EAvatarEvent.AllPartNotifyRefresh);
	}

	public void RemovePart(string partName)
	{
		AvatarPartHashList avatarPartMap = partData.avatarPartMap;
		if (avatarPartMap.TryGetValue(partName, out var value))
		{
			value.Dispose(sData.isForceUnload);
			avatarPartMap.Remove(value);
			SendMessage(EAvatarEvent.PartRemoved);
		}
	}

	public void ClearAllPart()
	{
		DisposeAllPart();
		partData.Reset();
		SendMessage(EAvatarEvent.AllPartCleared);
	}

	public void DisposeAllPart()
	{
		foreach (AvatarPart value in partData.avatarPartMap.Values)
		{
			value.Dispose(sData.isForceUnload);
		}
		m_isAllPartLoaded = false;
	}

	private void OnUpdateMaterial(MaterialMapUpdatedMessage message)
	{
		foreach (AvatarPart value2 in partData.avatarPartMap.Values)
		{
			value2.ClearColor();
			if (message.map.TryGetValue(value2.partType, out var value))
			{
				value2.UpdateMaterialData(value);
			}
			if (value2.partType != PartAsset.PartType.eyelash)
			{
				continue;
			}
			foreach (KeyValuePair<int, List<CustomBase>> item in message.eyeMap)
			{
				value2.UpdateMaterialData(item.Value);
			}
		}
	}

	public void ResetBonePosAndRotate(BoneSerializeData boneSerializeData)
	{
		foreach (AvatarPart value in partData.avatarPartMap.Values)
		{
			value.ResetBonePosAndRotate(boneSerializeData);
		}
	}

	public void ResetRendererBlendShape()
	{
		foreach (AvatarPart value in partData.avatarPartMap.Values)
		{
			value.ClearBlendShape();
		}
	}

	public void ChangeColor(Renderer renderer, string key, Color color)
	{
		AvatarPartHashList avatarPartMap = partData.avatarPartMap;
		int propId = Shader.PropertyToID(key);
		foreach (AvatarPart value in avatarPartMap.Values)
		{
			foreach (RendererData renderer2 in value.renderers)
			{
				if (renderer == renderer2.renderer)
				{
					renderer2.SetColor(propId, color);
				}
			}
		}
	}

	public void ResetAllPartBlockData()
	{
		foreach (KeyValuePair<string, AvatarPart> item in partData.avatarPartMap)
		{
			item.Value.ResetAllRendererBlockData();
		}
	}
}
