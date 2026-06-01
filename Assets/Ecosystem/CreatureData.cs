using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

public struct CreatureData : IComponentData
{
	public float3 position;
	public float3 velocity;
	public float energy;
	public Genome genome;
	public Biology biology;
	public float age;
	// neural network weights and creature state to be added
}

public struct Genome
{
	public Gene speed;
	public Gene size;

}

public struct Gene
{
	public float alleleA;
	public float alleleB;

	public int dominant;

	//possible that this needs to be a class that has functions for choosing the gene

}

public enum OrganismBrainState
{
	Idle,
	Wandering,
	Fleeing,

}

public struct Biology
{
	public float hunger; // perhaps i am complicating this too
}
