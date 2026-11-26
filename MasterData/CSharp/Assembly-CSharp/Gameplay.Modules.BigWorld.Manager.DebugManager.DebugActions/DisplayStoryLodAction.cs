using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Modules.BigWorld.Manager.DebugManager.DebugActions;

public class DisplayStoryLodAction : BattleDebugAction
{
	private readonly HashSet<BiologyAvatar> m_Visited = new HashSet<BiologyAvatar>();

	private readonly Dictionary<int, Text> m_TextNodes = new Dictionary<int, Text>();

	private readonly HashSet<int> m_UsedThisFrame = new HashSet<int>();

	private GameObject m_TextContainer;

	private GameObject m_TextPrefab;

	private const float FIXED_SCALE_FACTOR = 0.0005f;

	public DisplayStoryLodAction()
	{
		Group = "Preview";
		SaveKey = "Debug_Story_Avatar_LOD";
		DisplayName = "显示剧情Avatar-Lod";
		Active = false;
		OnActiveChanged = OnToggle;
	}

	private void OnToggle(bool active)
	{
		if (active)
		{
			EnsureTextContainer();
			UpdateSource.AddIndependentUpdate(OnUpdate, "DisplayStoryLodAction");
		}
		else
		{
			UpdateSource.RemoveIndependentUpdate(OnUpdate);
			ClearAllTextNodes();
		}
	}

	private void EnsureTextContainer()
	{
		if (!(m_TextContainer != null))
		{
			m_TextContainer = new GameObject("[StoryLodDebugTexts]");
			m_TextContainer.layer = LayerMask.NameToLayer("3DUI");
			Canvas canvas = m_TextContainer.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.WorldSpace;
			canvas.worldCamera = CameraManager.mainCamera;
			Object.DontDestroyOnLoad(m_TextContainer);
		}
	}

	private void OnUpdate()
	{
		StoryManager storyMgr = AzurWorld.StoryMgr;
		if (storyMgr == null || !storyMgr.IsPlaying)
		{
			HideAllTextNodes();
			return;
		}
		StorySection section = storyMgr.Section;
		if (section == null)
		{
			HideAllTextNodes();
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		if (mainCamera == null)
		{
			return;
		}
		EnsureTextContainer();
		m_Visited.Clear();
		m_UsedThisFrame.Clear();
		if (section.StoryType == StoryType.TimelineStory && section.m_BPlusTimeline != null)
		{
			BiologyAvatar[] componentsInChildren = section.m_BPlusTimeline.GetComponentsInChildren<BiologyAvatar>(includeInactive: false);
			foreach (BiologyAvatar biologyAvatar in componentsInChildren)
			{
				if (!(biologyAvatar == null) && !m_Visited.Contains(biologyAvatar))
				{
					m_Visited.Add(biologyAvatar);
					UpdateLodText(biologyAvatar, mainCamera);
				}
			}
		}
		if (section.layout != null && section.layout.characterActors != null)
		{
			foreach (CharacterActor characterActor in section.layout.characterActors)
			{
				BiologyAvatar biologyAvatar2 = characterActor?.avatar?.biologyAvatar;
				if (!(biologyAvatar2 == null) && !m_Visited.Contains(biologyAvatar2))
				{
					m_Visited.Add(biologyAvatar2);
					UpdateLodText(biologyAvatar2, mainCamera);
				}
			}
		}
		RecycleUnusedNodes();
	}

	private void UpdateLodText(BiologyAvatar avatar, Camera camera)
	{
		if ((bool)avatar)
		{
			Transform transform = avatar.bone?.headRoot;
			Vector3 vector = ((transform != null) ? transform.position : avatar.transform.position) + Vector3.up * 0.4f;
			Transform transform2 = camera.transform;
			Quaternion rotation = Quaternion.LookRotation(transform2.forward, transform2.up);
			float num = Vector3.Distance(vector, transform2.position) * 0.0005f;
			PartAsset.LodLv theoryLodLv = avatar.lod.theoryLodLv;
			string text = $"LOD: {theoryLodLv}";
			int instanceID = avatar.GetInstanceID();
			m_UsedThisFrame.Add(instanceID);
			Text orCreateTextNode = GetOrCreateTextNode(instanceID);
			orCreateTextNode.gameObject.SetActive(value: true);
			orCreateTextNode.text = text;
			orCreateTextNode.transform.position = vector;
			orCreateTextNode.transform.rotation = rotation;
			orCreateTextNode.transform.localScale = new Vector3(num, num, num);
			orCreateTextNode.color = Color.green;
			orCreateTextNode.alignment = TextAnchor.MiddleCenter;
		}
	}

	private Text GetOrCreateTextNode(int instanceId)
	{
		if (m_TextNodes.TryGetValue(instanceId, out var value) && value != null)
		{
			return value;
		}
		GameObject gameObject = new GameObject("StoryLodText");
		gameObject.transform.SetParent(m_TextContainer.transform, worldPositionStays: false);
		gameObject.layer = LayerMask.NameToLayer("3DUI");
		Text text = gameObject.AddComponent<Text>();
		text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		text.fontSize = 32;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 20f);
		m_TextNodes.set_Item(instanceId, text);
		return text;
	}

	private void RecycleUnusedNodes()
	{
		List<int> list = null;
		foreach (KeyValuePair<int, Text> textNode in m_TextNodes)
		{
			if (!m_UsedThisFrame.Contains(textNode.Key))
			{
				if (textNode.Value != null)
				{
					textNode.Value.gameObject.SetActive(value: false);
				}
				if (list == null)
				{
					list = new List<int>(4);
				}
				list.Add(textNode.Key);
			}
		}
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (m_TextNodes.TryGetValue(list.get_Item(i), out var value) && value != null)
			{
				Object.Destroy(value.gameObject);
			}
			m_TextNodes.Remove(list.get_Item(i));
		}
	}

	private void HideAllTextNodes()
	{
		foreach (KeyValuePair<int, Text> textNode in m_TextNodes)
		{
			if (textNode.Value != null)
			{
				textNode.Value.gameObject.SetActive(value: false);
			}
		}
	}

	private void ClearAllTextNodes()
	{
		foreach (KeyValuePair<int, Text> textNode in m_TextNodes)
		{
			if (textNode.Value != null)
			{
				Object.Destroy(textNode.Value.gameObject);
			}
		}
		m_TextNodes.Clear();
		if (m_TextContainer != null)
		{
			Object.Destroy(m_TextContainer);
			m_TextContainer = null;
		}
	}
}
