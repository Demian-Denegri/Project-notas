# Project-notas
NotasApp

Aplicación de notas y tareas estilo Any.do, desarrollada en C# como proyecto de práctica durante la Tecnicatura Superior en Desarrollo de Software (ISTEA).

OBJETIVO DEL PROYECTO

La idea es construir, de forma incremental, una app de gestión de notas/tareas que replique lo mejor de Any.do — pero con todas las funciones que ahí están detrás de un plan pago, acá disponibles gratis desde el arranque, y con algunas mejoras propias ("tuneadas") que no tiene la app original.

El desarrollo está pensado en fases, para ir sumando complejidad a medida que se incorporan nuevos conocimientos de la cursada (POO, SQL Server, arquitectura en capas).

✅ Estado actual — v1 (consola, en memoria)
Clase Nota con: Id, Título, Detalles, Fecha límite, Prioridad (enum: Baja/Media/Alta) y estado (Completada).
Clase GestorNotas con operaciones CRUD completas:
Agregar nota
Listar notas
Completar nota
Eliminar nota
Menú interactivo por consola (do-while + switch).
Persistencia en memoria (List<Nota>) — se pierde al cerrar el programa.
🚀 Roadmap — funciones planeadas
Fase 2 — Persistencia y organización
 Guardado en archivo local (.json o .txt) para no perder los datos al cerrar.
 Migración a SQL Server con stored procedures (reemplazando la lista en memoria).
 Categorías / listas personalizadas para agrupar notas (como las "listas" de Any.do).
 Subtareas dentro de una nota.
Fase 3 — Funciones "premium" gratis

Funciones que en Any.do están detrás de un plan pago, acá disponibles sin restricción:

 Recordatorios recurrentes (diarios, semanales, personalizados).
 Etiquetas / tags ilimitados por nota.
 Modo oscuro y temas personalizables.
 Exportación de notas (PDF / CSV).
 Estadísticas de productividad (tareas completadas por semana, racha de días, etc.).
Fase 4 — Funciones "tuneadas" (extra, no están en Any.do)
 Integración con impresión 3D: convertir una nota en orden de trabajo para Matecito3D.
 Sincronización entre dispositivos vía API propia.
 Búsqueda y filtros avanzados (por prioridad, vencidas, rango de fechas).
 Interfaz web o de escritorio (WPF / Blazor), además de la consola.
