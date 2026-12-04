using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleAutoPOD : IPOD
{
	public static readonly Func<BattleAutoPOD> FACTORY = () => new BattleAutoPOD();

	public static Func<BattleAutoPOD> DynamicFactory = FACTORY;

	public bool isOpen;

	public Vector2POD curTempPos;

	public Vector2POD curTempAspect;

	public BattleAutoPOD()
	{
	}

	public BattleAutoPOD(bool isOpen, Vector2POD curTempPos, Vector2POD curTempAspect)
	{
		this.isOpen = isOpen;
		this.curTempPos = curTempPos;
		this.curTempAspect = curTempAspect;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_boolean(isOpen);
		_out.Write_pod(curTempPos);
		_out.Write_pod(curTempAspect);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		isOpen = _in.Read_boolean();
		if (_in.HasRemaining())
		{
			curTempPos = _in.Read_pod(Vector2POD.DynamicFactory);
			if (_in.HasRemaining())
			{
				curTempAspect = _in.Read_pod(Vector2POD.DynamicFactory);
			}
		}
	}

	public BattleAutoPOD Clone()
	{
		BattleAutoPOD battleAutoPOD = DynamicFactory();
		battleAutoPOD.isOpen = isOpen;
		if (curTempPos != null)
		{
			battleAutoPOD.curTempPos = curTempPos.Clone();
		}
		if (curTempAspect != null)
		{
			battleAutoPOD.curTempAspect = curTempAspect.Clone();
		}
		return battleAutoPOD;
	}

	public void Clear()
	{
		isOpen = false;
		curTempPos = null;
		curTempAspect = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleAutoPOD [");
		stringBuilder.Append("isOpen=");
		stringBuilder.Append(isOpen);
		stringBuilder.Append(", curTempPos=");
		stringBuilder.Append(curTempPos);
		stringBuilder.Append(", curTempAspect=");
		stringBuilder.Append(curTempAspect);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
