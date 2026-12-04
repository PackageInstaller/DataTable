namespace CustomGamePlay;

public interface ISkillNetInfoMsg<T> where T : struct
{
	void SetInfo(ref T info);
}
