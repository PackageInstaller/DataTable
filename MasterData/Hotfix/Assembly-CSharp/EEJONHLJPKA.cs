using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class EEJONHLJPKA
{
	private static readonly string CIGIBNOOIFB = "OutfitCollectNew_Type{0}_IdGroup{1}";

	private Dictionary<uint, Dictionary<uint, int>> OPHIHAFLEGN = new Dictionary<uint, Dictionary<uint, int>>();

	private bool JAOJPLEIEKB;

	public void EMIPHNEDBMN()
	{
		if (!JAOJPLEIEKB)
		{
			JAOJPLEIEKB = true;
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
			{
				BLAIABHBPPN();
			});
		}
	}

	public bool BKDPAKFIPOM(uint CDIPFANGEPI, uint BDGGAGDOJOP)
	{
		uint num = BDGGAGDOJOP / 32;
		int num2 = (int)(BDGGAGDOJOP - num * 32);
		if (!OPHIHAFLEGN.TryGetValue(CDIPFANGEPI, out var value))
		{
			value = new Dictionary<uint, int>();
			OPHIHAFLEGN.Add(CDIPFANGEPI, value);
		}
		if (!value.TryGetValue(num, out var value2))
		{
			value2 = PGCDLFJOLEL.OOCOIBFDPPE(CIGIBNOOIFB, 0, CDIPFANGEPI, num);
			value.Add(num, value2);
		}
		int num3 = value2 | (1 << num2);
		if (value2 != num3)
		{
			value.set_Item(num, num3);
			return true;
		}
		return false;
	}

	public void NIJCKENBIHJ()
	{
		OPHIHAFLEGN.Clear();
	}

	private void BLAIABHBPPN()
	{
		foreach (KeyValuePair<uint, Dictionary<uint, int>> item in OPHIHAFLEGN)
		{
			foreach (KeyValuePair<uint, int> item2 in item.Value)
			{
				uint key = item2.Key;
				int value = item2.Value;
				if (value != PGCDLFJOLEL.OOCOIBFDPPE(CIGIBNOOIFB, 0, item.Key, key))
				{
					PGCDLFJOLEL.JLMFMPLFJFL(CIGIBNOOIFB, value, item.Key, key);
				}
			}
		}
		JAOJPLEIEKB = false;
	}

	public bool KKPMDNNJIFE(uint CDIPFANGEPI, uint IHCHOJFOAAJ)
	{
		uint num = IHCHOJFOAAJ / 32;
		int num2 = (int)(IHCHOJFOAAJ - num * 32);
		if (!OPHIHAFLEGN.TryGetValue(CDIPFANGEPI, out var value))
		{
			value = new Dictionary<uint, int>();
			OPHIHAFLEGN.Add(CDIPFANGEPI, value);
		}
		if (!value.TryGetValue(num, out var value2))
		{
			value2 = PGCDLFJOLEL.OOCOIBFDPPE(CIGIBNOOIFB, 0, CDIPFANGEPI, num);
			value.Add(num, value2);
		}
		return (value2 & (1 << num2)) == 0;
	}

	[CompilerGenerated]
	private void CCEGNODDMEO(object NAPOICNDPCB)
	{
		BLAIABHBPPN();
	}
}
