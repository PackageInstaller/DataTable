using System.Collections.Generic;
using CustomGamePlay;
using UnityEngine;

[ExecuteInEditMode]
public class TurretSpawnPoint : MonoBehaviour
{
	[Header("炮塔ID")]
	public int UniqueID;

	[Header("炮塔队列")]
	public ETeam Team;

	[Header("炮塔序列编号(外塔 1 中塔 2 内塔 3)")]
	public int Index;

	[Header("是否大本营（一旦被销毁就结束）")]
	public bool IsMainBase;

	[Header("前置连接炮塔序列标号列表（任意前置被销毁 则不无敌）")]
	public List<int> LinkIndexLst;
}
