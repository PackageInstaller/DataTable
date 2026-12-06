using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public class HEDJCNKCCCK
{
	[CompilerGenerated]
	private uint DCENHJPECAA__BackingField;

	[CompilerGenerated]
	private MNBCNOONEKO GNCOHEBGNKP__BackingField;

	[CompilerGenerated]
	private Dictionary<uint, FDNIAPHOKEI> EADJMGBMPPJ__BackingField;

	public uint MOLPHLKCLKJ
	{
		[CompilerGenerated]
		get
		{
			return DCENHJPECAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DCENHJPECAA__BackingField = value;
		}
	}

	public MNBCNOONEKO PLDKNIKPHPP
	{
		[CompilerGenerated]
		get
		{
			return GNCOHEBGNKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNCOHEBGNKP__BackingField = value;
		}
	}

	public Dictionary<uint, FDNIAPHOKEI> MDAELCOOLID
	{
		[CompilerGenerated]
		get
		{
			return EADJMGBMPPJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EADJMGBMPPJ__BackingField = value;
		}
	}

	public bool FBPCFNNAPPB(PACDLCIAFCK JJMOIGJDDKD)
	{
		if (MDAELCOOLID.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item in MDAELCOOLID)
		{
			if (item.Value.FBPCFNNAPPB(JJMOIGJDDKD))
			{
				return true;
			}
		}
		return false;
	}

	public HEDJCNKCCCK(NIDMNEDCDPG HEDKBIAPPDC)
	{
		MOLPHLKCLKJ = HEDKBIAPPDC.MOLPHLKCLKJ;
		if (MOLPHLKCLKJ == 0)
		{
			PLDKNIKPHPP = new MNBCNOONEKO();
		}
		else
		{
			PLDKNIKPHPP = LKPKEOCIFAI.NIGAIOEHJCM.GetDataById(MOLPHLKCLKJ);
		}
		MapField<uint, NIDMNEDCDPG.FNFFCOIACNP.FAKJHDOAEPO> mapField = HEDKBIAPPDC.DGFGGHDBILM;
		MDAELCOOLID = new Dictionary<uint, FDNIAPHOKEI>();
		foreach (KeyValuePair<uint, NIDMNEDCDPG.FNFFCOIACNP.FAKJHDOAEPO> item in mapField)
		{
			FDNIAPHOKEI value = new FDNIAPHOKEI(item.Value);
			MDAELCOOLID.Add(item.Key, value);
		}
	}

	public bool NJDMPAIDLJC()
	{
		if (MOLPHLKCLKJ == 0)
		{
			return false;
		}
		if (MDAELCOOLID.Count <= 0)
		{
			return false;
		}
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item in MDAELCOOLID)
		{
			foreach (uint item2 in item.Value.CCCAPBJCJFE)
			{
				if (item2 == 10)
				{
					return true;
				}
			}
		}
		return false;
	}

	public HEDJCNKCCCK(HEDJCNKCCCK MPMNFCICPNM)
	{
		MOLPHLKCLKJ = MPMNFCICPNM.MOLPHLKCLKJ;
		PLDKNIKPHPP = MPMNFCICPNM.PLDKNIKPHPP;
		MDAELCOOLID = new Dictionary<uint, FDNIAPHOKEI>();
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item in MPMNFCICPNM.MDAELCOOLID)
		{
			MDAELCOOLID.Add(item.Key, new FDNIAPHOKEI(item.Value));
		}
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ is HEDJCNKCCCK hEDJCNKCCCK))
		{
			return false;
		}
		if (!MOLPHLKCLKJ.Equals(hEDJCNKCCCK.MOLPHLKCLKJ))
		{
			return false;
		}
		if (!PLDKNIKPHPP.IHCHOJFOAAJ.Equals(hEDJCNKCCCK.PLDKNIKPHPP.IHCHOJFOAAJ))
		{
			return false;
		}
		if (MDAELCOOLID.Count != hEDJCNKCCCK.MDAELCOOLID.Count)
		{
			return false;
		}
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item in MDAELCOOLID)
		{
			hEDJCNKCCCK.MDAELCOOLID.TryGetValue(item.Key, out var value);
			if (value == null)
			{
				return false;
			}
			if (item.Value.EGCOAJNHLFH != value.EGCOAJNHLFH)
			{
				return false;
			}
			if (item.Value.CCCAPBJCJFE.Count != value.CCCAPBJCJFE.Count)
			{
				return false;
			}
			foreach (uint item2 in item.Value.CCCAPBJCJFE)
			{
				if (!value.CCCAPBJCJFE.Contains(item2))
				{
					return false;
				}
			}
		}
		return true;
	}

	public Dictionary<uint, bool> FGJOHJELMBL(HEDJCNKCCCK MPMNFCICPNM)
	{
		Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>();
		foreach (KeyValuePair<uint, FDNIAPHOKEI> item in MDAELCOOLID)
		{
			MPMNFCICPNM.MDAELCOOLID.TryGetValue(item.Key, out var value);
			if (value == null)
			{
				dictionary.Add(item.Key, value: false);
				continue;
			}
			if (item.Value.EGCOAJNHLFH != value.EGCOAJNHLFH)
			{
				dictionary.Add(item.Key, value: false);
				continue;
			}
			if (item.Value.CCCAPBJCJFE.Count != value.CCCAPBJCJFE.Count)
			{
				dictionary.Add(item.Key, value: false);
				continue;
			}
			foreach (uint item2 in item.Value.CCCAPBJCJFE)
			{
				if (!value.CCCAPBJCJFE.Contains(item2))
				{
					dictionary.Add(item.Key, value: false);
					break;
				}
			}
			if (!dictionary.ContainsKey(item.Key))
			{
				dictionary.Add(item.Key, value: true);
			}
		}
		return dictionary;
	}
}
