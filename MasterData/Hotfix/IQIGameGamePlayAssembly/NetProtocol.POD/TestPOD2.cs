using System;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class TestPOD2 : IPOD
{
	public static readonly Func<TestPOD2> FACTORY = () => new TestPOD2();

	public static Func<TestPOD2> DynamicFactory = FACTORY;

	public float f;

	public double d;

	public long l;

	public bool bx;

	public TestEnum testEnum;

	public TestPOD2()
	{
	}

	public TestPOD2(float f, double d, long l, bool bx, TestEnum testEnum)
	{
		this.f = f;
		this.d = d;
		this.l = l;
		this.bx = bx;
		this.testEnum = testEnum;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_float(f);
		_out.Write_double(d);
		_out.Write_long(l);
		_out.Write_boolean(bx);
		_out.Write_byte((sbyte)testEnum);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		f = _in.Read_float();
		if (!_in.HasRemaining())
		{
			return;
		}
		d = _in.Read_double();
		if (!_in.HasRemaining())
		{
			return;
		}
		l = _in.Read_long();
		if (_in.HasRemaining())
		{
			bx = _in.Read_boolean();
			if (_in.HasRemaining())
			{
				testEnum = (TestEnum)_in.Read_byte();
			}
		}
	}

	public TestPOD2 Clone()
	{
		TestPOD2 testPOD = DynamicFactory();
		testPOD.f = f;
		testPOD.d = d;
		testPOD.l = l;
		testPOD.bx = bx;
		testPOD.testEnum = testEnum;
		return testPOD;
	}

	public void Clear()
	{
		f = 0f;
		d = 0.0;
		l = 0L;
		bx = false;
		testEnum = (TestEnum)0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TestPOD2 [");
		stringBuilder.Append("f=");
		stringBuilder.Append(f);
		stringBuilder.Append(", d=");
		stringBuilder.Append(d);
		stringBuilder.Append(", l=");
		stringBuilder.Append(l);
		stringBuilder.Append(", bx=");
		stringBuilder.Append(bx);
		stringBuilder.Append(", testEnum=");
		stringBuilder.Append(testEnum);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
