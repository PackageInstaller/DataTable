namespace VGame.Battle.Model
{
	public class SimpleBuff : IHasHandler
	{
		public PassiveSkillInstance ownerSkill;

		public int buffConfigId;

		public int level;

		public Entity owner;

		public BuffGraph graph;

		protected AHandler _handlerCache;

		protected bool bFindHandler;

		public T GetHandler<T>() where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((1039750483), (895801411))));
			}
			if (!bFindHandler)
			{
				int num = 1;
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (449698386 ^ 0x9FBA1FB));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler);
				T val = handler;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (409587405));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				return null;
			}
			return _handlerCache as T;
		}

		public bool TryGetHandler<T>(out T handler) where T : AHandler
		{
			if (TraceRt.On)
			{
				TraceRt.E0((217219954));
			}
			if (!bFindHandler)
			{
				int num = ExprUtility.Xor((-2097817526), (-2097817525));
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (266464767));
				}
				bFindHandler = (byte)num != 0;
				HandlerHelper.TryGetHandler<T>(GetType(), out var handler2);
				T val = handler2;
				if (TraceRt.On)
				{
					TraceRt.WO((val), (ExprUtility.Xor((-425714328), (-418268281))));
				}
				_handlerCache = val;
			}
			if (_handlerCache == null)
			{
				handler = null;
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			handler = _handlerCache as T;
			return handler != null;
		}
	}
}
