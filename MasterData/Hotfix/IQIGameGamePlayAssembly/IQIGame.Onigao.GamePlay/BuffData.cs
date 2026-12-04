using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BuffData : ISerializeCustomPOD, IReusableClassWithFree, IReusableClass
{
	public int guid;

	public int buffID;

	public int maker;

	public int target;

	public int timeDuration;

	public int timeStart;

	public int maxStack;

	public int gourp;

	public int stack { get; private set; }

	public uint MaxStore => 20u;

	public void Serialize(SOutputStream _buf)
	{
		_buf.Write_int(guid);
		_buf.Write_int(buffID);
		_buf.Write_int(maker);
		_buf.Write_int(target);
		_buf.Write_int(timeDuration);
		_buf.Write_int(timeStart);
		_buf.Write_int(stack);
		_buf.Write_int(maxStack);
		_buf.Write_int(gourp);
	}

	public void DeSerialize(SInputStream _buf)
	{
		guid = _buf.Read_int();
		buffID = _buf.Read_int();
		maker = _buf.Read_int();
		target = _buf.Read_int();
		timeDuration = _buf.Read_int();
		timeStart = _buf.Read_int();
		stack = _buf.Read_int();
		maxStack = _buf.Read_int();
		gourp = _buf.Read_int();
	}

	public static BuffData Create(BuffHandler rHandler)
	{
		if (rHandler == null)
		{
			return null;
		}
		BuffData buffData = ClassPool.Get<BuffData>();
		buffData.guid = rHandler.guid;
		buffData.buffID = rHandler.buffID;
		buffData.maker = rHandler.maker?.unit.guid ?? 0;
		buffData.target = rHandler.target.unit.guid;
		buffData.timeDuration = rHandler.timeDuration;
		buffData.timeStart = rHandler.timeStart;
		buffData.stack = rHandler.stack;
		buffData.maxStack = rHandler.maxStack;
		buffData.gourp = rHandler.gourp;
		return buffData;
	}

	public void OnReset()
	{
		guid = 0;
		buffID = 0;
		maker = 0;
		target = 0;
		gourp = 0;
		maxStack = 0;
		timeDuration = 0;
		timeStart = 0;
		stack = 0;
	}

	public void Free()
	{
		ClassPool.Put(this);
	}
}
