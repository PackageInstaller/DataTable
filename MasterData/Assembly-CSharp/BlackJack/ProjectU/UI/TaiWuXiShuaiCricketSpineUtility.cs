using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class TaiWuXiShuaiCricketSpineUtility
{
	private sealed class SpineDataParser
	{
		private readonly int[] m_slotTypeToIndexMap = new int[m_slotNames.Length];

		private readonly Dictionary<Skin, AttachmentDataParser> m_skinAttachmentMap = new Dictionary<Skin, AttachmentDataParser>();

		private readonly HashSet<string> m_showDefaultSlots = new HashSet<string>();

		public string SkeletonHash { get; private set; }

		public SpineDataParser(SkeletonData p1)
		{
			Rebuild(p1);
		}

		public void Rebuild(SkeletonData p1)
		{
			SkeletonHash = p1.Hash;
			m_skinAttachmentMap.Clear();
			for (int i = 0; i < m_slotNames.Length; i++)
			{
				SlotData slotData = p1.FindSlot(m_slotNames[i]);
				m_slotTypeToIndexMap[i] = slotData?.Index ?? (-1);
			}
		}

		public void SetDisplay(int p1, Skeleton p2, Skin p3, bool p4)
		{
			if (!m_skinAttachmentMap.TryGetValue(p3, out var value))
			{
				value = new AttachmentDataParser(p3);
				m_skinAttachmentMap.Add(p3, value);
			}
			m_showDefaultSlots.Clear();
			p2.SetSlotsToSetupPose();
			Slot[] items = p2.Slots.Items;
			for (int i = 0; i < m_slotNames.Length; i++)
			{
				int num = m_slotTypeToIndexMap[i];
				if (num < 0 || num >= p2.Slots.Count)
				{
					continue;
				}
				string text = m_slotNames[i];
				bool flag = true;
				bool flag2;
				if (!(flag2 = value.TryGetAttachment(num, p1, out var p5)))
				{
					flag = !m_optionalSlots.Contains(text);
					if (value.TryGetAttachment(num, -1, out p5))
					{
						flag2 = true;
						m_showDefaultSlots.Add(text);
					}
				}
				if (m_showOnlyDefaultSlots.TryGetValue(text, out var value2) && !m_showDefaultSlots.Contains(value2))
				{
					flag = false;
				}
				items[num].A = (flag ? 1f : 0f);
				if (!flag)
				{
					continue;
				}
				if (flag2)
				{
					p2.SetAttachment(text, p5);
				}
				if (m_hideOtherSlots.TryGetValue(text, out var value3))
				{
					Slot slot = p2.FindSlot(value3);
					if (slot != null)
					{
						slot.A = 0f;
					}
					m_showDefaultSlots.Remove(value3);
				}
			}
			Slot slot2 = p2.FindSlot("Cercus_m");
			if (slot2 != null)
			{
				slot2.A = (p4 ? 1f : 0f);
			}
		}
	}

	private sealed class AttachmentDataParser
	{
		private readonly Dictionary<int, string> m_attachmentIdToNameMap = new Dictionary<int, string>();

		public AttachmentDataParser(Skin p1)
		{
			foreach (Skin.SkinEntry attachment in p1.GetAttachments())
			{
				string name = attachment.Name;
				if (!string.IsNullOrEmpty(name))
				{
					if (TryGetAttachmentTemplateId(name, out var p2))
					{
						m_attachmentIdToNameMap.set_Item(GetAttachmentKey(attachment.SlotIndex, p2), name);
					}
					else if (name.get_Chars(name.Length - 1) == 'c')
					{
						m_attachmentIdToNameMap.set_Item(GetAttachmentKey(attachment.SlotIndex, -1), name);
					}
				}
			}
		}

		public bool TryGetAttachment(int p1, int p2, out string p3)
		{
			return m_attachmentIdToNameMap.TryGetValue(GetAttachmentKey(p1, p2), out p3);
		}
	}

	private const int AttachmentIdOffset = 1000;

	private const int DefaultAttachmentId = -1;

	private static readonly string[] m_slotNames = new string[59]
	{
		"Head", "Headdec", "Eyes", "Neck", "Body", "Cirrus_l", "Cirrus_r", "Cirrus_l2", "Cirrus_r2", "Trophi_l",
		"Trophi_r", "Trophi_l2", "Trophi_r2", "Trophi_m", "Trophi_lmask", "Trophi_rmask", "Wing_l", "Wing_r", "WingLmask", "WingRmask",
		"Wing_l_1", "Wing_r_1", "WingLmask_1", "WingRmask_1", "Wing_l_2", "Wing_r_2", "WingLmask_2", "WingRmask_2", "FrontLeg_l", "FrontLeg_r",
		"FrontPaw_l", "FrontPaw_r", "FrontLeg_lmask", "FrontLeg_rmask", "MidLeg_l", "MidLeg_r", "MidPaw_l", "MidPaw_r", "MidLeg_lmask", "MidLeg_rmask",
		"MidPaw_lmask", "MidPaw_rmask", "BackLeg_l", "BackLeg_r", "BackPaw_l", "BackPaw_r", "BackLeg_lmask", "BackLeg_rmask", "BackPaw_lmask", "BackPaw_rmask",
		"Leg_l", "Leg_r", "LegPaw_l", "LegPaw_r", "Leg_lmask", "Leg_rmask", "Cercus_l", "Cercus_r", "Cercus_m"
	};

	private static readonly HashSet<string> m_optionalSlots = new HashSet<string>
	{
		"Cirrus_l2", "Cirrus_r2", "Trophi_l2", "Trophi_r2", "Trophi_m", "WingLmask", "WingRmask", "Wing_l_1", "Wing_r_1", "WingLmask_1",
		"WingRmask_1", "Wing_l_2", "Wing_r_2", "WingLmask_2", "WingRmask_2", "MidLeg_l", "MidLeg_r", "MidPaw_l", "MidPaw_r", "MidLeg_lmask",
		"MidLeg_rmask", "MidPaw_lmask", "MidPaw_rmask"
	};

	private static readonly Dictionary<string, string> m_showOnlyDefaultSlots = new Dictionary<string, string>
	{
		{ "Trophi_lmask", "Trophi_l" },
		{ "Trophi_rmask", "Trophi_r" },
		{ "FrontLeg_lmask", "FrontLeg_l" },
		{ "FrontLeg_rmask", "FrontLeg_r" },
		{ "BackLeg_lmask", "BackLeg_l" },
		{ "BackLeg_rmask", "BackLeg_r" },
		{ "BackPaw_lmask", "BackPaw_l" },
		{ "BackPaw_rmask", "BackPaw_r" },
		{ "Leg_lmask", "Leg_l" },
		{ "Leg_rmask", "Leg_r" }
	};

	private static readonly Dictionary<string, string> m_hideOtherSlots = new Dictionary<string, string> { { "Trophi_m", "Trophi_l" } };

	private static readonly Dictionary<SkeletonData, SpineDataParser> m_spineDataParsers = new Dictionary<SkeletonData, SpineDataParser>();

	public static bool TrySetDisplay(SkeletonGraphic p1, TaiWuXiShuaiCricketType p2, int p3, int p4, int p5, bool p6, out Color p7)
	{
		p7 = Color.white;
		if (p1 == null || !TryGetDisplayInfo(p2, p3, p4, p5, out var p8, out p7))
		{
			return false;
		}
		p1.Initialize(overwrite: false);
		Skeleton skeleton = p1.Skeleton;
		if (skeleton == null || skeleton.Data == null)
		{
			return false;
		}
		Skin defaultSkin = skeleton.Data.DefaultSkin;
		if (defaultSkin == null)
		{
			return false;
		}
		if (!m_spineDataParsers.TryGetValue(skeleton.Data, out var value))
		{
			value = new SpineDataParser(skeleton.Data);
			m_spineDataParsers.Add(skeleton.Data, value);
		}
		else if (value.SkeletonHash != skeleton.Data.Hash)
		{
			value.Rebuild(skeleton.Data);
		}
		value.SetDisplay(p8, skeleton, defaultSkin, p6);
		p1.SetVerticesDirty();
		return true;
	}

	private static bool TryGetDisplayInfo(TaiWuXiShuaiCricketType p1, int p2, int p3, int p4, out int p5, out Color p6)
	{
		p5 = 0;
		p6 = Color.white;
		switch (p1)
		{
		case TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal:
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p2);
			if (configDataTaiWuXiShuaiCricketNormalColorInfo == null)
			{
				return false;
			}
			if (p3 <= 0)
			{
				return false;
			}
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiCricketPartInfo(p3) == null)
			{
				return false;
			}
			p5 = p3;
			TryParseColor(configDataTaiWuXiShuaiCricketNormalColorInfo.DisplayColor, out p6);
			break;
		}
		case TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor:
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p4) == null)
			{
				return false;
			}
			p5 = p4;
			break;
		case TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare:
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiRareCricketInfo(p4) == null)
			{
				return false;
			}
			p5 = p4;
			break;
		default:
			return false;
		}
		return p5 > 0;
	}

	private static bool TryParseColor(string p1, out Color p2)
	{
		p2 = Color.white;
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		return ColorUtility.TryParseHtmlString((p1.get_Chars(0) == '#') ? p1 : ("#" + p1), out p2);
	}

	private static int GetAttachmentKey(int p1, int p2)
	{
		return p1 * 1000 + p2;
	}

	private static bool TryGetAttachmentTemplateId(string p1, out int p2)
	{
		p2 = 0;
		int num = p1.Length - 1;
		while (num >= 0 && (p1.get_Chars(num) == '_' || char.IsDigit(p1.get_Chars(num))))
		{
			num--;
		}
		for (num++; num < p1.Length && p1.get_Chars(num) == '_'; num++)
		{
		}
		int i;
		for (i = num; i < p1.Length && char.IsDigit(p1.get_Chars(i)); i++)
		{
		}
		if (i > num)
		{
			return int.TryParse(p1.Substring(num, i - num), out p2);
		}
		return false;
	}
}
