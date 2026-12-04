using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class SkillResponse : IReusableClass
{
	public SkillPart curPart;

	public SkillPart nextPart;

	public bool triggeredExecution;

	public List<SkillEffectiveContext> partContext = new List<SkillEffectiveContext>();

	public uint MaxStore => 5u;

	public void OnReset()
	{
		for (int i = 0; i < partContext.Count; i++)
		{
			ClassPool.Put(partContext.get_Item(i));
		}
		partContext.Clear();
		curPart = null;
		nextPart = null;
		triggeredExecution = false;
	}

	public SkillEffectiveContext CreateContext()
	{
		SkillEffectiveContext skillEffectiveContext = ClassPool.Get<SkillEffectiveContext>();
		partContext.Add(skillEffectiveContext);
		return skillEffectiveContext;
	}
}
