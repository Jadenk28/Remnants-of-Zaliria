using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Parallax : MonoBehaviour
{
    public Camera cam;
    public Transform followTarget;
    //Start position of parallax game object
    Vector2 startingPosition;
    //Starting Z value fo parallax game object
    float startingZ;
    //Distance camera moved from parallax game object
    float zDistanceFromTarget => transform.position.z - followTarget.transform.position.z;
    //Distance that the camera has moved from the starting position of the parallax object
    Vector2 camMoveSinceStart  => (Vector2) cam.transform.position - startingPosition;
    //Further object from player faster parallax obj move. Drag z value closer to target makes it slower
    float parallaxFactor => Math.Abs(zDistanceFromTarget) / clippingPlane;

    float clippingPlane => (cam.transform.position.z + (zDistanceFromTarget > 0 ? cam.farClipPlane : cam.nearClipPlane));

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingPosition = transform.position;
        startingZ = transform.position.z;
    }

    // Update is called once per frame
    void Update()
    {   //When target moves parallax object move with it's * multiplier
        Vector2 newPosition = startingPosition + camMoveSinceStart * parallaxFactor;
       // Target moves on target traval * parallax factor, Z stays conssitent regardless
        transform.position = new Vector3(newPosition.x, newPosition.y, startingZ );
    } 
}
