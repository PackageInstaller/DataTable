using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using UnityEngine;

public class EventSystemTest : MonoBehaviour
{
	private void Start()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.SkillTest1, Test1);
		Singleton<EventManager>.Instance._0024wob(EventID.SkillTest1, Test2);
		Singleton<EventManager>.Instance._0024wob(EventID.SkillTest1, Test1);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.SkillTest1, Test3);
	}

	private void Update()
	{
	}

	private void Test1()
	{
	}

	private void Test2()
	{
	}

	private void Test3(int p1)
	{
	}
}
