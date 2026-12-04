using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class PetAttrPOD : IPOD
{
	public static readonly Func<PetAttrPOD> FACTORY = () => new PetAttrPOD();

	public static Func<PetAttrPOD> DynamicFactory = FACTORY;

	public int attrId;

	public int attrValue;

	public int randomAttrPoolId;

	public PetAttrPOD()
	{
	}

	public PetAttrPOD(int attrId, int attrValue, int randomAttrPoolId)
	{
		this.attrId = attrId;
		this.attrValue = attrValue;
		this.randomAttrPoolId = randomAttrPoolId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(attrId);
		_out.Write_int(attrValue);
		_out.Write_int(randomAttrPoolId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		attrId = _in.Read_int();
		if (_in.HasRemaining())
		{
			attrValue = _in.Read_int();
			if (_in.HasRemaining())
			{
				randomAttrPoolId = _in.Read_int();
			}
		}
	}

	public PetAttrPOD Clone()
	{
		PetAttrPOD petAttrPOD = DynamicFactory();
		petAttrPOD.attrId = attrId;
		petAttrPOD.attrValue = attrValue;
		petAttrPOD.randomAttrPoolId = randomAttrPoolId;
		return petAttrPOD;
	}

	public void Clear()
	{
		attrId = 0;
		attrValue = 0;
		randomAttrPoolId = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PetAttrPOD [");
		stringBuilder.Append("attrId=");
		stringBuilder.Append(attrId);
		stringBuilder.Append(", attrValue=");
		stringBuilder.Append(attrValue);
		stringBuilder.Append(", randomAttrPoolId=");
		stringBuilder.Append(randomAttrPoolId);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
