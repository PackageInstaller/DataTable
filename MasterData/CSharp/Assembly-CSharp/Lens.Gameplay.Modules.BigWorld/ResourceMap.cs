using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class ResourceMap
{
	public List<int> summonUnitID = new List<int>();

	public List<int> summonItemUnitID = new List<int>();

	public List<int> extraSkills = new List<int>();

	public List<string> effects = new List<string>();

	public List<string> timelines = new List<string>();

	public List<string> models = new List<string>();

	public List<string> textures = new List<string>();

	public List<string> audios = new List<string>();

	public List<string> hitEffects = new List<string>();

	public List<PreloadHenShinInfo> henShinInfos = new List<PreloadHenShinInfo>();

	public List<string> graphs = new List<string>();

	public List<string> bullets = new List<string>();

	public List<int> bulletExtraPreloadCounts = new List<int>();

	public List<int> bulletElements = new List<int>();

	public List<TElementParams> elements = new List<TElementParams>();

	public List<SkillAnimation> allSkillAnimations = new List<SkillAnimation>();

	public List<PreloadSummonInfo> allSummonInfos = new List<PreloadSummonInfo>();

	public List<WeaponSkinEffectEntry> weaponSkinEffects = new List<WeaponSkinEffectEntry>();

	public int GetBulletExtraPreloadCount(int index)
	{
		if (index < 0 || bullets == null || index >= bullets.Count || bulletExtraPreloadCounts == null || index >= bulletExtraPreloadCounts.Count)
		{
			return 0;
		}
		return Math.Max(0, bulletExtraPreloadCounts.get_Item(index));
	}

	public int GetBulletExtraPreloadCount(string path)
	{
		int num = 0;
		if (bullets == null || string.IsNullOrEmpty(path))
		{
			return num;
		}
		for (int i = 0; i < bullets.Count; i++)
		{
			if (string.Equals(bullets.get_Item(i), path, StringComparison.Ordinal))
			{
				num = Math.Max(num, GetBulletExtraPreloadCount(i));
			}
		}
		return num;
	}

	public bool SetBulletExtraPreloadCount(string path, int count)
	{
		if (bullets == null || string.IsNullOrEmpty(path) || !bullets.Contains(path))
		{
			return false;
		}
		AlignBulletExtraPreloadCounts();
		for (int i = 0; i < bullets.Count; i++)
		{
			if (string.Equals(bullets.get_Item(i), path, StringComparison.Ordinal))
			{
				bulletExtraPreloadCounts.set_Item(i, Math.Max(0, count));
			}
		}
		return true;
	}

	private void AlignBulletExtraPreloadCounts()
	{
		if (bulletExtraPreloadCounts == null)
		{
			bulletExtraPreloadCounts = new List<int>();
		}
		int num = bullets?.Count ?? 0;
		if (bulletExtraPreloadCounts.Count > num)
		{
			bulletExtraPreloadCounts.RemoveRange(num, bulletExtraPreloadCounts.Count - num);
		}
		while (bulletExtraPreloadCounts.Count < num)
		{
			bulletExtraPreloadCounts.Add(0);
		}
	}

	public void CollectBulletExtraPreloadCounts(Dictionary<string, int> countsByPath)
	{
		if (bullets == null || countsByPath == null)
		{
			return;
		}
		for (int i = 0; i < bullets.Count; i++)
		{
			string text = bullets.get_Item(i);
			if (!string.IsNullOrEmpty(text))
			{
				countsByPath.TryGetValue(text, out var value);
				countsByPath.set_Item(text, Math.Max(value, GetBulletExtraPreloadCount(i)));
			}
		}
	}

	public void RestoreBulletExtraPreloadCounts(Dictionary<string, int> countsByPath)
	{
		bulletExtraPreloadCounts = new List<int>();
		if (bullets == null)
		{
			return;
		}
		foreach (string bullet in bullets)
		{
			int value = 0;
			if (!string.IsNullOrEmpty(bullet))
			{
				countsByPath?.TryGetValue(bullet, out value);
			}
			bulletExtraPreloadCounts.Add(Math.Max(0, value));
		}
	}

	public void Merge(ResourceMap resourceMap)
	{
		if (resourceMap == null)
		{
			return;
		}
		foreach (int item in resourceMap.summonUnitID)
		{
			if (!summonUnitID.Contains(item))
			{
				summonUnitID.Add(item);
			}
		}
		foreach (int item2 in resourceMap.summonItemUnitID)
		{
			if (!summonItemUnitID.Contains(item2))
			{
				summonItemUnitID.Add(item2);
			}
		}
		foreach (int extraSkill in resourceMap.extraSkills)
		{
			if (!extraSkills.Contains(extraSkill))
			{
				extraSkills.Add(extraSkill);
			}
		}
		foreach (string effect in resourceMap.effects)
		{
			if (!effects.Contains(effect))
			{
				effects.Add(effect);
			}
		}
		foreach (string timeline in resourceMap.timelines)
		{
			if (!timelines.Contains(timeline))
			{
				timelines.Add(timeline);
			}
		}
		foreach (string model in resourceMap.models)
		{
			if (!models.Contains(model))
			{
				models.Add(model);
			}
		}
		foreach (string texture in resourceMap.textures)
		{
			if (!textures.Contains(texture))
			{
				textures.Add(texture);
			}
		}
		foreach (string audio in resourceMap.audios)
		{
			if (!audios.Contains(audio))
			{
				audios.Add(audio);
			}
		}
		foreach (string hitEffect in resourceMap.hitEffects)
		{
			if (!hitEffects.Contains(hitEffect))
			{
				hitEffects.Add(hitEffect);
			}
		}
		foreach (string graph in resourceMap.graphs)
		{
			if (!graphs.Contains(graph))
			{
				graphs.Add(graph);
			}
		}
		if (bullets == null)
		{
			bullets = new List<string>();
		}
		AlignBulletExtraPreloadCounts();
		if (resourceMap.bullets != null)
		{
			for (int i = 0; i < resourceMap.bullets.Count; i++)
			{
				string text = resourceMap.bullets.get_Item(i);
				int count = Math.Max(GetBulletExtraPreloadCount(text), resourceMap.GetBulletExtraPreloadCount(i));
				if (!bullets.Contains(text))
				{
					bullets.Add(text);
					bulletExtraPreloadCounts.Add(0);
				}
				SetBulletExtraPreloadCount(text, count);
			}
		}
		foreach (int bulletElement in resourceMap.bulletElements)
		{
			if (!bulletElements.Contains(bulletElement))
			{
				bulletElements.Add(bulletElement);
			}
		}
		foreach (SkillAnimation allSkillAnimation in resourceMap.allSkillAnimations)
		{
			if (!allSkillAnimations.Contains(allSkillAnimation))
			{
				allSkillAnimations.Add(allSkillAnimation);
			}
		}
		foreach (PreloadSummonInfo allSummonInfo in resourceMap.allSummonInfos)
		{
			if (!allSummonInfos.Contains(allSummonInfo))
			{
				allSummonInfos.Add(allSummonInfo);
			}
		}
		foreach (WeaponSkinEffectEntry value in resourceMap.weaponSkinEffects)
		{
			if (!weaponSkinEffects.Exists((WeaponSkinEffectEntry e) => e.skinId == value.skinId && e.effectPath == value.effectPath))
			{
				weaponSkinEffects.Add(value);
			}
		}
		foreach (PreloadHenShinInfo value2 in resourceMap.henShinInfos)
		{
			int num = henShinInfos.FindIndex((PreloadHenShinInfo p) => p.enemyId == value2.enemyId);
			if (num == -1)
			{
				henShinInfos.Add(value2.Clone());
				continue;
			}
			foreach (string stateName in value2.stateNames)
			{
				if (!henShinInfos.get_Item(num).stateNames.Contains(stateName))
				{
					henShinInfos.get_Item(num).stateNames.Add(stateName);
				}
			}
		}
	}
}
