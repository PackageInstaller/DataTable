using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHomeSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__homeLv;

	private byte[] __pbn__homeName;

	[ProtoMember(1, Name = "home_lv")]
	public uint homeLv
	{
		get
		{
			return __pbn__homeLv.GetValueOrDefault();
		}
		set
		{
			__pbn__homeLv = value;
		}
	}

	[ProtoMember(2, Name = "home_name")]
	public byte[] homeName
	{
		get
		{
			return __pbn__homeName;
		}
		set
		{
			__pbn__homeName = value;
		}
	}

	[ProtoMember(3, Name = "builds")]
	public List<Build> builds { get; } = new List<Build>();

	[ProtoMember(4, Name = "del_builds")]
	public uint[] delBuilds { get; set; }

	[ProtoMember(5, Name = "home_builds")]
	public List<WorldMapHomeBuild> homeBuilds { get; } = new List<WorldMapHomeBuild>();

	[ProtoMember(6, Name = "shortcut_bars")]
	public List<ShortcutBar> shortcutBars { get; } = new List<ShortcutBar>();

	[ProtoMember(7, Name = "technology")]
	public TechnologyTypeList technology { get; set; }

	[ProtoMember(8, Name = "buff_builds")]
	public List<WorldBuffBuild> buffBuilds { get; } = new List<WorldBuffBuild>();

	[ProtoMember(9, Name = "tree")]
	public HomeTree tree { get; set; }

	[ProtoMember(10, Name = "formula")]
	public List<HomeFormulaInfo> formulas { get; } = new List<HomeFormulaInfo>();

	[ProtoMember(11, Name = "home_hub")]
	public HomeHub homeHub { get; set; }

	[ProtoMember(12, Name = "wishlist")]
	public List<HomeMaterialWishlist> wishlists { get; } = new List<HomeMaterialWishlist>();

	[ProtoMember(13, Name = "del_wishlist")]
	public uint[] delWishlists { get; set; }

	[ProtoMember(14, Name = "dorm")]
	public HomeDormData dorm { get; set; }

	[ProtoMember(15, Name = "recent_products")]
	public List<HomeRecentProduction> recentProducts { get; } = new List<HomeRecentProduction>();

	[ProtoMember(16, Name = "home_level_new_base")]
	public HomeLevelNewBase homeLevelNewBase { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHomeLv(uint homeLv)
	{
		if (!ProtoPoolBase.CheckDefault(homeLv))
		{
			this.homeLv = homeLv;
		}
	}

	public bool ShouldSerializeHomeLv()
	{
		return __pbn__homeLv.HasValue;
	}

	public void ResetHomeLv()
	{
		__pbn__homeLv = null;
	}

	public void SetHomeName(byte[] homeName)
	{
		if (!ProtoPoolBase.CheckDefault(homeName))
		{
			this.homeName = homeName;
		}
	}

	public bool ShouldSerializeHomeName()
	{
		return __pbn__homeName != null;
	}

	public void ResetHomeName()
	{
		__pbn__homeName = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHomeLv();
		ResetHomeName();
		foreach (Build build in builds)
		{
			if (build != null)
			{
				ProtoFactory.Recycle(build);
			}
		}
		builds.Clear();
		delBuilds = null;
		foreach (WorldMapHomeBuild homeBuild in homeBuilds)
		{
			if (homeBuild != null)
			{
				ProtoFactory.Recycle(homeBuild);
			}
		}
		homeBuilds.Clear();
		foreach (ShortcutBar shortcutBar in shortcutBars)
		{
			if (shortcutBar != null)
			{
				ProtoFactory.Recycle(shortcutBar);
			}
		}
		shortcutBars.Clear();
		if (technology != null)
		{
			ProtoFactory.Recycle(technology);
			technology = null;
		}
		foreach (WorldBuffBuild buffBuild in buffBuilds)
		{
			if (buffBuild != null)
			{
				ProtoFactory.Recycle(buffBuild);
			}
		}
		buffBuilds.Clear();
		if (tree != null)
		{
			ProtoFactory.Recycle(tree);
			tree = null;
		}
		foreach (HomeFormulaInfo formula in formulas)
		{
			if (formula != null)
			{
				ProtoFactory.Recycle(formula);
			}
		}
		formulas.Clear();
		if (homeHub != null)
		{
			ProtoFactory.Recycle(homeHub);
			homeHub = null;
		}
		foreach (HomeMaterialWishlist wishlist in wishlists)
		{
			if (wishlist != null)
			{
				ProtoFactory.Recycle(wishlist);
			}
		}
		wishlists.Clear();
		delWishlists = null;
		if (dorm != null)
		{
			ProtoFactory.Recycle(dorm);
			dorm = null;
		}
		foreach (HomeRecentProduction recentProduct in recentProducts)
		{
			if (recentProduct != null)
			{
				ProtoFactory.Recycle(recentProduct);
			}
		}
		recentProducts.Clear();
		if (homeLevelNewBase != null)
		{
			ProtoFactory.Recycle(homeLevelNewBase);
			homeLevelNewBase = null;
		}
	}
}
