using System;
using System.Collections.Generic;
using System.Linq;

public class GCNAMMLAGHD<T>
{
	private List<T> KIIABIINLFL;

	private int KDBOLMAOALG;

	private int FIHHAEBCDHI;

	private int CFHCKFGPCFO;

	private int LMPNNOAMICJ;

	private const int MIMPNMDKGML = 4;

	private const int EHEODNCPKPF = 200;

	public int PLOJGEPEHHL => CFHCKFGPCFO;

	public GCNAMMLAGHD()
	{
		KIIABIINLFL = new List<T>();
	}

	public T ABAGPCLKKKO()
	{
		if (CFHCKFGPCFO == 0)
		{
			throw new InvalidOperationException("Queue is empty.");
		}
		return KIIABIINLFL.get_Item(KDBOLMAOALG);
	}

	private void NMGNBBLFIGM(int HGBFLAPDKOG)
	{
		T[] array = new T[HGBFLAPDKOG];
		if (CFHCKFGPCFO > 0)
		{
			if (KDBOLMAOALG < FIHHAEBCDHI)
			{
				KIIABIINLFL.CopyTo(KDBOLMAOALG, array, 0, CFHCKFGPCFO);
			}
			else
			{
				KIIABIINLFL.CopyTo(KDBOLMAOALG, array, 0, KIIABIINLFL.Count - KDBOLMAOALG);
				KIIABIINLFL.CopyTo(0, array, KIIABIINLFL.Count - KDBOLMAOALG, FIHHAEBCDHI);
			}
		}
		KIIABIINLFL = array.ToList();
		KDBOLMAOALG = 0;
		FIHHAEBCDHI = ((CFHCKFGPCFO != HGBFLAPDKOG) ? CFHCKFGPCFO : 0);
		LMPNNOAMICJ++;
	}

	public T KMDEGGEEDPL()
	{
		if (CFHCKFGPCFO == 0)
		{
			throw new InvalidOperationException("Queue is empty.");
		}
		T result = KIIABIINLFL.get_Item(KDBOLMAOALG);
		KIIABIINLFL.set_Item(KDBOLMAOALG, default(T));
		KDBOLMAOALG = (KDBOLMAOALG + 1) % KIIABIINLFL.Count;
		CFHCKFGPCFO--;
		LMPNNOAMICJ++;
		return result;
	}

	public void KGCAKNEOCGF(T OIAPNLFMIFI)
	{
		if (CFHCKFGPCFO == KIIABIINLFL.Count)
		{
			int num = (int)((long)KIIABIINLFL.Count * 200L / 100);
			if (num < KIIABIINLFL.Count + 4)
			{
				num = KIIABIINLFL.Count + 4;
			}
			NMGNBBLFIGM(num);
		}
		KIIABIINLFL.set_Item(FIHHAEBCDHI, OIAPNLFMIFI);
		FIHHAEBCDHI = (FIHHAEBCDHI + 1) % KIIABIINLFL.Count;
		CFHCKFGPCFO++;
		LMPNNOAMICJ++;
	}

	public GCNAMMLAGHD(int HGBFLAPDKOG)
	{
		if (HGBFLAPDKOG < 0)
		{
			throw new ArgumentOutOfRangeException("Queue ctor : capacity is illegal");
		}
		KIIABIINLFL = new List<T>(HGBFLAPDKOG);
		KDBOLMAOALG = 0;
		FIHHAEBCDHI = 0;
		CFHCKFGPCFO = 0;
	}

	public void NIJCKENBIHJ()
	{
		KIIABIINLFL.Clear();
		KDBOLMAOALG = 0;
		FIHHAEBCDHI = 0;
		CFHCKFGPCFO = 0;
		LMPNNOAMICJ++;
	}
}
