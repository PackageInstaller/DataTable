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

		public SpineDataParser(SkeletonData _1)
		{
			Rebuild(_1);
		}

		public void Rebuild(SkeletonData _1)
		{
			SkeletonHash = _1.Hash;
			m_skinAttachmentMap.Clear();
			for (int i = 0; i < m_slotNames.Length; i++)
			{
				SlotData slotData = _1.FindSlot(m_slotNames[i]);
				m_slotTypeToIndexMap[i] = slotData?.Index ?? (-1);
			}
		}

		public void SetDisplay(int _1, Skeleton _1, Skin _1, bool _1)
		{
			if (!m_skinAttachmentMap.TryGetValue(_1, out var value))
			{
				value = new AttachmentDataParser(_1);
				m_skinAttachmentMap.Add(_1, value);
			}
			m_showDefaultSlots.Clear();
			_1.SetSlotsToSetupPose();
			Slot[] items = _1.Slots.Items;
			for (int i = 0; i < m_slotNames.Length; i++)
			{
				int num = m_slotTypeToIndexMap[i];
				if (num < 0 || num >= _1.Slots.Count)
				{
					continue;
				}
				string text = m_slotNames[i];
				bool flag = true;
				bool flag2;
				if (!(flag2 = value.TryGetAttachment(num, _1, out var _2)))
				{
					flag = !m_optionalSlots.Contains(text);
					if (value.TryGetAttachment(num, -1, out _2))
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
					_1.SetAttachment(text, _2);
				}
				if (m_hideOtherSlots.TryGetValue(text, out var value3))
				{
					Slot slot = _1.FindSlot(value3);
					if (slot != null)
					{
						slot.A = 0f;
					}
					m_showDefaultSlots.Remove(value3);
				}
			}
			Slot slot2 = _1.FindSlot("Cercus_m");
			if (slot2 != null)
			{
				slot2.A = (_1 ? 1f : 0f);
			}
		}
	}

	private sealed class AttachmentDataParser
	{
		private readonly Dictionary<int, string> m_attachmentIdToNameMap = new Dictionary<int, string>();

		public AttachmentDataParser(Skin _1)
		{
			foreach (Skin.SkinEntry attachment in _1.GetAttachments())
			{
				string name = attachment.Name;
				if (!string.IsNullOrEmpty(name))
				{
					if (TryGetAttachmentTemplateId(name, out var _2))
					{
						m_attachmentIdToNameMap.set_Item(GetAttachmentKey(attachment.SlotIndex, _2), name);
					}
					else if (name.get_Chars(name.Length - 1) == 'c')
					{
						m_attachmentIdToNameMap.set_Item(GetAttachmentKey(attachment.SlotIndex, -1), name);
					}
				}
			}
		}

		public bool TryGetAttachment(int _1, int _1, out string _1)
		{
			return m_attachmentIdToNameMap.TryGetValue(GetAttachmentKey(_1, _1), out _1);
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

	public static bool TrySetDisplay(SkeletonGraphic _1, TaiWuXiShuaiCricketType _1, int _1, int _1, int _1, bool _1, out Color _1)
	{
		_1 = Color.white;
		if (_1 == null || !TryGetDisplayInfo(_1, _1, _1, _1, out var _2, out _1))
		{
			return false;
		}
		_1.Initialize(overwrite: false);
		Skeleton skeleton = _1.Skeleton;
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
		value.SetDisplay(_2, skeleton, defaultSkin, _1);
		_1.SetVerticesDirty();
		return true;
	}

	private static bool TryGetDisplayInfo(TaiWuXiShuaiCricketType _1, int _1, int _1, int _1, out int _1, out Color _1)
	{
		_1 = 0;
		_1 = Color.white;
		switch (_1)
		{
		case TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal:
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1);
			if (configDataTaiWuXiShuaiCricketNormalColorInfo == null)
			{
				return false;
			}
			if (_1 <= 0)
			{
				return false;
			}
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1) == null)
			{
				return false;
			}
			_1 = _1;
			TryParseColor(configDataTaiWuXiShuaiCricketNormalColorInfo.DisplayColor, out _1);
			break;
		}
		case TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor:
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1) == null)
			{
				return false;
			}
			_1 = _1;
			break;
		case TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare:
			if (ConfigDataHelper.ConfigDataLoader.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1) == null)
			{
				return false;
			}
			_1 = _1;
			break;
		default:
			return false;
		}
		return _1 > 0;
	}

	private static bool TryParseColor(string _1, out Color _1)
	{
		_1 = Color.white;
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		return ColorUtility.TryParseHtmlString((_1.get_Chars(0) == '#') ? _1 : ("#" + _1), out _1);
	}

	private static int GetAttachmentKey(int _1, int _1)
	{
		return _1 * 1000 + _1;
	}

	private static bool TryGetAttachmentTemplateId(string _1, out int _1)
	{
		_1 = 0;
		int num = _1.Length - 1;
		while (num >= 0 && (_1.get_Chars(num) == '_' || char.IsDigit(_1.get_Chars(num))))
		{
			num--;
		}
		for (num++; num < _1.Length && _1.get_Chars(num) == '_'; num++)
		{
		}
		int i;
		for (i = num; i < _1.Length && char.IsDigit(_1.get_Chars(i)); i++)
		{
		}
		if (i > num)
		{
			return int.TryParse(_1.Substring(num, i - num), out _1);
		}
		return false;
	}
}
