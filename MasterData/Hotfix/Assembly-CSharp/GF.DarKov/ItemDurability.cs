using System;
using UnityEngine;

namespace GF.DarKov;

[Serializable]
public class ItemDurability
{
	private uint _currentDurability;

	private uint _canFixDurability;

	private uint _maxDurability;

	private bool _showDurability;

	public uint CurrentDurability
	{
		get
		{
			return _currentDurability;
		}
		private set
		{
			_currentDurability = value;
		}
	}

	public uint CanFixDurability
	{
		get
		{
			return _canFixDurability;
		}
		private set
		{
			_canFixDurability = value;
		}
	}

	public uint MaxDurability
	{
		get
		{
			return _maxDurability;
		}
		private set
		{
			_maxDurability = value;
		}
	}

	public unsafe bool ShowDurability
	{
		get
		{
			return _showDurability;
		}
		private set
		{
			//IL_0006: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			int num = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			if (!float.IsFinite(num))
			{
				throw new ArithmeticException();
			}
			if (5 == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ > num)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		}
	}

	public float Percentage
	{
		get
		{
			uint num = ((_canFixDurability != 0) ? _canFixDurability : _maxDurability);
			if (num == 0)
			{
				return 100f;
			}
			return (float)_currentDurability / (float)num * 100f;
		}
	}

	public bool GCHPOGABPMD()
	{
		if (_showDurability)
		{
			return _currentDurability >= _maxDurability;
		}
		return true;
	}

	public Color AKKFFLCGCPN()
	{
		if (!_showDurability)
		{
			return Color.white;
		}
		if (FMPJKDLGEFN())
		{
			return Color.red;
		}
		if (DBLMBMMNBPN())
		{
			return new Color(1f, 0.5f, 0f);
		}
		if (GJLCMMIDDGE())
		{
			return Color.yellow;
		}
		return Color.green;
	}

	public void ODCNBGAFKBP(uint GOGJIKLCEGG)
	{
		if (_showDurability)
		{
			_canFixDurability = ((GOGJIKLCEGG > _maxDurability) ? _maxDurability : GOGJIKLCEGG);
		}
	}

	public void MJLOCCEFIGP(uint CGELDMNFBKD)
	{
		_maxDurability = CGELDMNFBKD;
		if (_currentDurability > CGELDMNFBKD)
		{
			_currentDurability = CGELDMNFBKD;
		}
		if (_canFixDurability > CGELDMNFBKD)
		{
			_canFixDurability = CGELDMNFBKD;
		}
	}

	public override string ToString()
	{
		return string.Empty;
	}

	public unsafe void IIOGBHDLHJE(bool IDJOLHPECMD)
	{
		//IL_0006: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		int num = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		if (!float.IsFinite(num))
		{
			throw new ArithmeticException();
		}
		if (5 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ > num)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public string ACPONDEONFH()
	{
		return string.Empty;
	}

	public bool GJLCMMIDDGE()
	{
		if (_showDurability && Percentage > 30f)
		{
			return Percentage <= 80f;
		}
		return false;
	}

	public bool FMPJKDLGEFN()
	{
		if (_showDurability)
		{
			return _currentDurability == 0;
		}
		return false;
	}

	public ItemDurability(uint CGELDMNFBKD, bool IDJOLHPECMD = true)
	{
		IFFKCACBJGE();
		MJLOCCEFIGP(CGELDMNFBKD);
		_showDurability = IDJOLHPECMD;
		if (IDJOLHPECMD && CGELDMNFBKD != 0)
		{
			_currentDurability = CGELDMNFBKD;
		}
	}

	public void NPDMGKJOMDO()
	{
		if (_showDurability && _maxDurability != 0)
		{
			_currentDurability = _maxDurability;
		}
	}

	public void GGMBBFPLMHH()
	{
		IFFKCACBJGE();
	}

	public bool ENGBKLEJAEP()
	{
		if (_showDurability)
		{
			return Percentage > 80f;
		}
		return false;
	}

	public void FPFNJANNCMJ(uint GOGJIKLCEGG)
	{
		if (_showDurability)
		{
			_currentDurability = ((GOGJIKLCEGG > _maxDurability) ? _maxDurability : GOGJIKLCEGG);
		}
	}

	public uint EEOPLCOGJAJ(uint POPJFGEKDCO)
	{
		if (!_showDurability || POPJFGEKDCO == 0 || _maxDurability == 0)
		{
			return 0u;
		}
		uint num = _maxDurability - _currentDurability;
		uint num2 = ((POPJFGEKDCO >= num) ? num : POPJFGEKDCO);
		_currentDurability += num2;
		return num2;
	}

	private void IFFKCACBJGE()
	{
		_currentDurability = 0u;
		_canFixDurability = 0u;
		_maxDurability = 0u;
		_showDurability = false;
	}

	public ItemDurability MIAONEDPMMA()
	{
		return new ItemDurability
		{
			_currentDurability = _currentDurability,
			_canFixDurability = _canFixDurability,
			_maxDurability = _maxDurability,
			_showDurability = _showDurability
		};
	}

	public uint BNMLADOLKFO(uint LOKMLJIFKIO)
	{
		if (!_showDurability || LOKMLJIFKIO == 0 || _currentDurability == 0)
		{
			return 0u;
		}
		_ = _currentDurability;
		uint num = ((LOKMLJIFKIO >= _currentDurability) ? _currentDurability : LOKMLJIFKIO);
		_currentDurability -= num;
		return num;
	}

	public ItemDurability()
	{
		IFFKCACBJGE();
	}

	public bool DBLMBMMNBPN()
	{
		if (_showDurability && Percentage <= 30f)
		{
			return Percentage > 0f;
		}
		return false;
	}
}
