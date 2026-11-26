using System.Collections.Generic;

namespace Lens.Gameplay.Story.ResStream;

public class StoryResStreamConfigAsset : StoryConfigBaseAsset
{
	public const int CurrentDataVersion = 1;

	public int dataVersion;

	public bool isEnableResStream;

	public List<StoryRefIndexRecord> refIndex = new List<StoryRefIndexRecord>();

	public List<BindingRecord> bindingIndex = new List<BindingRecord>();

	public List<VfxResEntry> vfx = new List<VfxResEntry>();

	public List<VfxResEntry> vfxMobile = new List<VfxResEntry>();

	public List<VfxResEntry> commonVfx = new List<VfxResEntry>();

	public List<CharacterResEntry> characters = new List<CharacterResEntry>();

	public List<L2dOrSpineResEntry> l2dOrSpines = new List<L2dOrSpineResEntry>();

	public List<AssetResEntry> assets = new List<AssetResEntry>();

	public List<BakedAssetEntry> baked = new List<BakedAssetEntry>();

	public IEnumerable<StoryResEntry> AllEntries()
	{
		foreach (VfxResEntry item in vfx)
		{
			yield return item;
		}
		foreach (VfxResEntry item2 in vfxMobile)
		{
			yield return item2;
		}
		foreach (VfxResEntry item3 in commonVfx)
		{
			yield return item3;
		}
		foreach (CharacterResEntry character in characters)
		{
			yield return character;
		}
		foreach (L2dOrSpineResEntry l2dOrSpine in l2dOrSpines)
		{
			yield return l2dOrSpine;
		}
		foreach (AssetResEntry asset in assets)
		{
			yield return asset;
		}
		foreach (BakedAssetEntry item4 in baked)
		{
			yield return item4;
		}
	}

	public void MergeFrom(StoryResStreamConfigAsset other)
	{
		refIndex.AddRange(other.refIndex);
		bindingIndex.AddRange(other.bindingIndex);
		vfx.AddRange(other.vfx);
		vfxMobile.AddRange(other.vfxMobile);
		commonVfx.AddRange(other.commonVfx);
		characters.AddRange(other.characters);
		l2dOrSpines.AddRange(other.l2dOrSpines);
		assets.AddRange(other.assets);
		baked.AddRange(other.baked);
	}

	public void ClearAll()
	{
		refIndex.Clear();
		bindingIndex.Clear();
		vfx.Clear();
		vfxMobile.Clear();
		commonVfx.Clear();
		characters.Clear();
		l2dOrSpines.Clear();
		assets.Clear();
		baked.Clear();
	}

	public void RemoveByUnderBPlus(bool isUnderBPlus)
	{
		refIndex.RemoveAll((StoryRefIndexRecord r) => r.isUnderBPlus == isUnderBPlus);
		bindingIndex.RemoveAll((BindingRecord b) => b.isUnderBPlus == isUnderBPlus);
		vfx.RemoveAll((VfxResEntry e) => e.isUnderBPlus == isUnderBPlus);
		vfxMobile.RemoveAll((VfxResEntry e) => e.isUnderBPlus == isUnderBPlus);
		commonVfx.RemoveAll((VfxResEntry e) => e.isUnderBPlus == isUnderBPlus);
		characters.RemoveAll((CharacterResEntry e) => e.isUnderBPlus == isUnderBPlus);
		l2dOrSpines.RemoveAll((L2dOrSpineResEntry e) => e.isUnderBPlus == isUnderBPlus);
		assets.RemoveAll((AssetResEntry e) => e.isUnderBPlus == isUnderBPlus);
		baked.RemoveAll((BakedAssetEntry e) => e.isUnderBPlus == isUnderBPlus);
	}
}
