namespace ET
{
	internal static class IETTaskExtension
	{
		internal static void SetContext(this IETTask task, object context)
		{
			if (WrappersManagerImpl.IsPatched(323))
			{
				WrappersManagerImpl.GetPatch(323).__Gen_Wrap_23(task, context);
				return;
			}
			do
			{
				if (task.TaskType == TaskType.ContextTask)
				{
					((ETTask<object>)task).SetResult(context);
					break;
				}
				task.TaskType = TaskType.WithContext;
				object context2 = task.Context;
				task.Context = context;
				task = context2 as IETTask;
			}
			while (task != null && task.TaskType != TaskType.WithContext);
		}
	}
}
