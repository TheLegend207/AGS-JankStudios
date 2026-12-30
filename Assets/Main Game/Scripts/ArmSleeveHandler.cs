using System;
using UnityEngine;
using UnityEngine.Animations;

public class ArmSleeveHandler : MonoBehaviour
{
    [Header("Materials")]
    public Material cardHolder1;
    public Material cardHolder2;
    public Material cardHolder3;

    [Header("Renderers")]
    public Renderer cardHolder1Renderer;
    public Renderer cardHolder2Renderer;
    public Renderer cardHolder3Renderer;

    public RandomisedAttacks randomisedAttacks;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cardHolder1 = randomisedAttacks.emptyMat;
        cardHolder2 = randomisedAttacks.emptyMat;
        cardHolder3 = randomisedAttacks.emptyMat;
        UpdateSleeveCards();
    }
    // Update is called once per frame
    void Update()
    {

    }

    public void UpdateSleeveCards()
    {
        cardHolder1Renderer.material = cardHolder1;
        cardHolder2Renderer.material = cardHolder2;
        cardHolder3Renderer.material = cardHolder3;
    }
}
