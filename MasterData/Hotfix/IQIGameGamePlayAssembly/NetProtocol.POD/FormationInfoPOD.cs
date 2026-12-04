using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class FormationInfoPOD : IPOD
{
	public static readonly Func<FormationInfoPOD> FACTORY = () => new FormationInfoPOD();

	public static Func<FormationInfoPOD> DynamicFactory = FACTORY;

	public int formId;

	public string formName;

	public int captainHeroCid;

	private Dictionary<int, FormationHeroInfoPOD> m_heroes;

	public Dictionary<int, FormationHeroInfoPOD> heroes
	{
		get
		{
			if (m_heroes == null)
			{
				m_heroes = new Dictionary<int, FormationHeroInfoPOD>();
			}
			return m_heroes;
		}
		private set
		{
			m_heroes = value;
		}
	}

	public Dictionary<int, FormationHeroInfoPOD> unsafe_heroes
	{
		get
		{
			return m_heroes;
		}
		set
		{
			m_heroes = value;
		}
	}

	public FormationInfoPOD()
	{
	}

	public FormationInfoPOD(int formId, string formName, int captainHeroCid, Dictionary<int, FormationHeroInfoPOD> heroes)
	{
		this.formId = formId;
		this.formName = formName;
		this.captainHeroCid = captainHeroCid;
		m_heroes = heroes;
	}

	public void Serial(SOutputStream _out)
	{
		if (formId != 0)
		{
			_out.WriteByte(1);
			_out.Write_int(formId);
		}
		if (formName != null)
		{
			_out.WriteByte(2);
			_out.Write_string(formName);
		}
		if (captainHeroCid != 0)
		{
			_out.WriteByte(3);
			_out.Write_int(captainHeroCid);
		}
		if (m_heroes != null)
		{
			_out.WriteByte(4);
			_out.Write_map_int_pod(m_heroes);
		}
	}

	public void UnSerial(SInputStream _in)
	{
		while (_in.HasRemaining())
		{
			switch ((int)_in.ReadByte())
			{
			case 1:
				formId = _in.Read_int();
				break;
			case 2:
				formName = _in.Read_string();
				break;
			case 3:
				captainHeroCid = _in.Read_int();
				break;
			case 4:
				m_heroes = _in.Read_map_int_pod(FormationHeroInfoPOD.DynamicFactory);
				break;
			default:
				_in.SkipBinary();
				break;
			}
		}
	}

	public FormationInfoPOD Clone()
	{
		FormationInfoPOD o = DynamicFactory();
		o.formId = formId;
		o.formName = formName;
		o.captainHeroCid = captainHeroCid;
		if (m_heroes != null)
		{
			o.m_heroes = new Dictionary<int, FormationHeroInfoPOD>();
			m_heroes.ToList().ForEach((KeyValuePair<int, FormationHeroInfoPOD> kv) =>
			{
				o.m_heroes.Add(kv.Key, kv.Value?.Clone());
			});
		}
		return o;
	}

	public void Clear()
	{
		formId = 0;
		formName = null;
		captainHeroCid = 0;
		m_heroes = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FormationInfoPOD [");
		stringBuilder.Append("formId=");
		stringBuilder.Append(formId);
		stringBuilder.Append(", formName=");
		stringBuilder.Append(formName);
		stringBuilder.Append(", captainHeroCid=");
		stringBuilder.Append(captainHeroCid);
		stringBuilder.Append(", heroes=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_heroes));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
